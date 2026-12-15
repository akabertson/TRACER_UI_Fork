/*
-----------------------------------------------------------------------------------
TRACER FOUNDATION -
Toolset for Realtime Animation, Collaboration & Extended Reality

Copyright (c) 2024 Filmakademie Baden-Wuerttemberg, Animationsinstitut R&D Labs
https://research.animationsinstitut.de/tracer 
https://github.com/FilmakademieRnd/TRACER

TRACER FOUNDATION is a development by Filmakademie Baden-Wuerttemberg,
Animationsinstitut R&D Labs in the scope of the EU funded project
MAX-R (101070072) and funding on the own behalf of Filmakademie Baden-Wuerttemberg.
Former EU projects Dreamspace (610005) and SAUCE (780470) have inspired the
TRACER FOUNDATION development.

This program is distributed in the hope that it will be useful, but WITHOUT
ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS
FOR A PARTICULAR PURPOSE. See the MIT License for more details.
You should have received a copy of the MIT License along with this program;
if not go to https://opensource.org/licenses/MIT
-----------------------------------------------------------------------------------
*/

//! @file "FloatingMenuArranger.cs"
//! @brief Arranges the windows of the region Floating (placing, pushing aside, dragging rules, closing off screen).
//! @author Thomas Krüger
//! @version 0
//! @date 16.12.2026

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Sits on the region Floating. Applies the rules of the floating windows: stored or prefab
    //! position, pushing aside (animated), no moving over other menus, closing when dragged out of
    //! the screen. All calculations are done by the FloatingLayoutSolver in the local space of the region.
    //!
    [RequireComponent(typeof(MenuRegionView))]
    public class FloatingMenuArranger : MonoBehaviour
    {
        private class Entry
        {
            public RectTransform frame;
            public string key;
            public MenuFrameAnimator animator;
            public RectTransform handle;
            public bool outOfScreen;
        }

        private class Move
        {
            public Entry entry;
            public Vector3 from;
            public Vector3 to;
        }

        [Header("Overlap")]
        [Tooltip("True: floating windows may overlap each other and docked menus (no pushing aside, no blocking while dragging).")]
        [SerializeField] private bool m_allowOverlap = false;

        [Header("Pushing aside")]
        [Tooltip("Duration of the movement when a window is pushed aside. 0 = at once. Nothing is calculated or can be dragged meanwhile.")]
        [SerializeField, Range(0f, 0.5f)] private float m_pushDuration = 0.2f;

        [Header("Closing when released")]
        [Tooltip("A window is closed when released, if more than this share of its width is outside the screen (left or right).")]
        [SerializeField, Range(0f, 1f)] private float m_horizontalCloseFraction = 0.8f;
        [Tooltip("A window is closed when released, if more than this share of its drag handle is outside the screen (top or bottom).")]
        [SerializeField, Range(0f, 1f)] private float m_verticalHandleCloseFraction = 0.5f;

        private readonly List<Entry> m_entries = new List<Entry>();
        private readonly List<MenuRegionView> m_dockedRegions = new List<MenuRegionView>();
        private readonly Dictionary<MenuRegionView, int> m_frameCounts = new Dictionary<MenuRegionView, int>();
        private readonly Vector3[] m_corners = new Vector3[4];

        private MenuRegionView m_region;
        private MenuShellView m_shell;
        private UIManager m_manager;
        private FloatingWindowPositionStore m_store;
        private Coroutine m_pushRoutine;
        private bool m_resolvePending = false;
        private Entry m_pendingFixed;
        private bool m_boundsWarned = false;
        private bool m_managerWarned = false;

        //! True while windows are pushed aside. Nothing can be dragged meanwhile.
        public bool IsBusy => m_pushRoutine != null;

        private void OnEnable()
        {
            m_region = GetComponent<MenuRegionView>();
            m_shell = GetComponentInParent<MenuShellView>();
            if (m_store == null)
                m_store = new FloatingWindowPositionStore();

            m_region.frameAdded += OnFloatingFrameAdded;
            m_region.frameRemoved += OnFloatingFrameRemoved;

            if (m_shell != null)
            {
                foreach (MenuRegionView region in m_shell.Regions)
                {
                    if (region == null || region == m_region)
                        continue;
                    m_dockedRegions.Add(region);
                    m_frameCounts[region] = 0;
                    region.frameAdded += OnDockedFrameAdded;
                    region.frameRemoved += OnDockedFrameRemoved;
                    region.collapsedChanged += OnDockedCollapsedChanged;
                }
            }

            TrySubscribeManager();
        }

        private void Start()
        {
            // the UIManager was not available in OnEnable
            if (m_manager == null && !TrySubscribeManager() && !m_managerWarned)
            {
                m_managerWarned = true;
                Helpers.Log("FloatingMenuArranger: UIManager not found. 'Reset window positions' has no effect.", Helpers.logMsgType.WARNING);
            }
        }

        private void OnDisable()
        {
            if (m_region != null)
            {
                m_region.frameAdded -= OnFloatingFrameAdded;
                m_region.frameRemoved -= OnFloatingFrameRemoved;
            }

            foreach (MenuRegionView region in m_dockedRegions)
            {
                if (region == null)
                    continue;
                region.frameAdded -= OnDockedFrameAdded;
                region.frameRemoved -= OnDockedFrameRemoved;
                region.collapsedChanged -= OnDockedCollapsedChanged;
            }
            m_dockedRegions.Clear();
            m_frameCounts.Clear();
            m_entries.Clear();

            m_pushRoutine = null;
            m_resolvePending = false;
            m_pendingFixed = null;

            if (m_manager != null)
                m_manager.windowPositionsResetRequested -= OnPositionsResetRequested;
            m_manager = null;
        }

        //!
        //! Called by the MenuDragHandle while dragging. Moves the frame as far as the rules allow and
        //! shows the feedback if the frame is dragged so far out of the screen that it would be closed.
        //! @param delta The desired movement in the local space of the region.
        //! @param handle The drag handle (used for the vertical check), may be null.
        //! @return False if the frame is not a floating window of this arranger (nothing was moved).
        //!
        public bool TryMove(RectTransform frame, Vector2 delta, RectTransform handle = null)
        {
            Entry entry = Find(frame);
            if (entry == null)
                return false;

            // nothing can be moved while windows are pushed aside
            if (m_pushRoutine != null)
                return true;

            entry.handle = handle;

            if (!m_allowOverlap)
            {
                List<Rect> obstacles = GetDockedObstacles();
                foreach (Entry other in m_entries)
                {
                    if (other != entry)
                        obstacles.Add(GetFrameRect(other.frame));
                }
                delta = FloatingLayoutSolver.ConstrainMove(GetFrameRect(frame), delta, obstacles);
            }
            frame.localPosition += (Vector3)delta;

            SetOutOfScreen(entry, IsOutOfScreen(entry));
            return true;
        }

        //!
        //! Called by the MenuDragHandle when the drag ends. Closes the window if it is dragged so far out
        //! of the screen that the feedback is shown, otherwise stores its position.
        //!
        public void EndMove(RectTransform frame)
        {
            Entry entry = Find(frame);
            if (entry == null || m_pushRoutine != null)
                return;

            if (entry.outOfScreen)
            {
                // the frame closes with its animation, the feedback stays until it is gone
                m_store.Remove(entry.key);
                m_region.RequestClose(entry.frame, entry.key);
                return;
            }

            m_store.Set(entry.key, Normalize(GetFrameRect(frame).center, GetBounds()));
        }

        private void OnFloatingFrameAdded(object sender, MenuFrameEventArgs e)
        {
            // the frame size must be valid before it is measured
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(e.Frame);

            Entry entry = new Entry { frame = e.Frame, key = e.Key, animator = e.Frame.GetComponent<MenuFrameAnimator>() };
            m_entries.Add(entry);

            // R1: stored position, otherwise the position of the prefab
            if (m_store.TryGet(e.Key, out Vector2 normalized))
            {
                Rect bounds = GetBounds();
                Vector2 target = bounds.min + Vector2.Scale(normalized, bounds.size);
                Vector2 shift = target - GetFrameRect(e.Frame).center;
                e.Frame.localPosition += (Vector3)shift;
            }

            // R2: the new window stays, the others make room
            Resolve(entry);
        }

        private void OnFloatingFrameRemoved(object sender, MenuFrameEventArgs e)
        {
            Entry entry = Find(e.Frame);
            if (entry != null)
                m_entries.Remove(entry);
        }

        private void OnDockedFrameAdded(object sender, MenuFrameEventArgs e)
        {
            MenuRegionView region = (MenuRegionView)sender;
            m_frameCounts[region] = m_frameCounts[region] + 1;
            // R4
            Resolve(null);
        }

        private void OnDockedFrameRemoved(object sender, MenuFrameEventArgs e)
        {
            MenuRegionView region = (MenuRegionView)sender;
            m_frameCounts[region] = Mathf.Max(0, m_frameCounts[region] - 1);
        }

        private void OnDockedCollapsedChanged(object sender, bool collapsed)
        {
            // R4
            Resolve(null);
        }

        private void OnPositionsResetRequested(object sender, System.EventArgs e)
        {
            // R6: open windows stay where they are
            m_store.Clear();
        }

        //!
        //! Pushes the windows out of the docked regions and out of each other (animated).
        //! While a push is running nothing is calculated, the request is done afterwards.
        //! @param fixedEntry The window that keeps its place (the new one), may be null.
        //!
        private void Resolve(Entry fixedEntry)
        {
            if (m_pushRoutine != null)
            {
                m_resolvePending = true;
                if (fixedEntry != null)
                    m_pendingFixed = fixedEntry;
                return;
            }

            Rect bounds = GetBounds();
            // with overlap allowed the windows are only kept inside the visible area
            List<Rect> placed = m_allowOverlap ? new List<Rect>() : GetDockedObstacles();
            List<Move> moves = new List<Move>();

            if (fixedEntry != null)
                Plan(fixedEntry, placed, bounds, moves);

            foreach (Entry entry in m_entries)
            {
                if (entry != fixedEntry)
                    Plan(entry, placed, bounds, moves);
            }

            if (moves.Count == 0)
                return;

            if (m_pushDuration <= 0f || !isActiveAndEnabled)
            {
                foreach (Move move in moves)
                    move.entry.frame.localPosition = move.to;
                return;
            }

            m_pushRoutine = StartCoroutine(PushRoutine(moves));
        }

        //! R7: the window stays visible, an overlap is the last resort and is logged. It never closes.
        private void Plan(Entry entry, List<Rect> placed, Rect bounds, List<Move> moves)
        {
            Rect rect = GetFrameRect(entry.frame);
            Vector2 shift = FloatingLayoutSolver.PushOut(rect, placed, bounds, out bool resolved);

            if (shift != Vector2.zero)
            {
                Vector3 from = entry.frame.localPosition;
                moves.Add(new Move { entry = entry, from = from, to = from + (Vector3)shift });
            }

            if (!m_allowOverlap)
                placed.Add(new Rect(rect.position + shift, rect.size));

            if (!resolved)
                Helpers.Log("Floating window '" + entry.key + "' has no free place. It overlaps other menus.", Helpers.logMsgType.WARNING);
        }

        private IEnumerator PushRoutine(List<Move> moves)
        {
            float duration = Mathf.Min(m_pushDuration, 0.5f);
            float time = 0f;
            while (time < duration)
            {
                time += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / duration));
                foreach (Move move in moves)
                {
                    if (IsAlive(move.entry))
                        move.entry.frame.localPosition = Vector3.Lerp(move.from, move.to, t);
                }
                yield return null;
            }

            foreach (Move move in moves)
            {
                if (IsAlive(move.entry))
                    move.entry.frame.localPosition = move.to;
            }

            m_pushRoutine = null;
            if (m_resolvePending)
            {
                Entry pending = m_pendingFixed;
                m_resolvePending = false;
                m_pendingFixed = null;
                Resolve(pending != null && IsAlive(pending) ? pending : null);
            }
        }

        private bool IsAlive(Entry entry)
        {
            return entry.frame != null && m_entries.Contains(entry);
        }

        //!
        //! True if the window is dragged so far out of the screen that it would be closed when released.
        //! Left and right: a share of the whole window, top and bottom: a share of the drag handle.
        //!
        private bool IsOutOfScreen(Entry entry)
        {
            Rect bounds = GetBounds();
            Rect rect = GetFrameRect(entry.frame);

            float horizontal = rect.width > 0f
                ? Mathf.Max(bounds.xMin - rect.xMin, rect.xMax - bounds.xMax) / rect.width
                : 0f;

            Rect handle = entry.handle != null ? GetHandleRect(entry) : rect;
            float vertical = handle.height > 0f
                ? Mathf.Max(bounds.yMin - handle.yMin, handle.yMax - bounds.yMax) / handle.height
                : 0f;

            return horizontal > m_horizontalCloseFraction || vertical > m_verticalHandleCloseFraction;
        }

        private static void SetOutOfScreen(Entry entry, bool outOfScreen)
        {
            if (entry.outOfScreen == outOfScreen)
                return;
            entry.outOfScreen = outOfScreen;
            if (entry.animator != null)
                entry.animator.SetOutOfBoundsWarning(outOfScreen);
        }

        //!
        //! Rects of the docked regions that are occupied: regions that show frames, and the visible
        //! tab of collapsed regions.
        //!
        private List<Rect> GetDockedObstacles()
        {
            List<Rect> obstacles = new List<Rect>();
            foreach (MenuRegionView region in m_dockedRegions)
            {
                if (region == null)
                    continue;

                if (region.IsCollapsed)
                {
                    // MenuRegionView does not expose its collapsed content: use everything that
                    // is active in the region and not part of the (inactive) content root
                    bool any = false;
                    Rect union = new Rect();
                    foreach (RectTransform child in region.GetComponentsInChildren<RectTransform>(false))
                    {
                        if (child == region.transform || child.IsChildOf(region.ContentRoot))
                            continue;
                        Rect r = GetRect(child);
                        union = any ? Union(union, r) : r;
                        any = true;
                    }
                    if (any)
                        obstacles.Add(union);
                }
                else if (m_frameCounts[region] > 0 && region.ContentRoot.gameObject.activeInHierarchy)
                {
                    obstacles.Add(GetRect(region.ContentRoot));
                }
            }
            return obstacles;
        }

        //! The visible area: the safe frame of the shell (otherwise the floating region itself).
        private Rect GetBounds()
        {
            if (m_shell != null && m_shell.SafeFrame != null)
                return GetRect(m_shell.SafeFrame);

            if (!m_boundsWarned)
            {
                m_boundsWarned = true;
                Helpers.Log("FloatingMenuArranger: no SafeFrame found. The floating region is used as visible area.", Helpers.logMsgType.WARNING);
            }
            return GetRect(m_region.ContentRoot);
        }

        //! The rect of a RectTransform in the local space of the floating region.
        private Rect GetRect(RectTransform rt)
        {
            RectTransform space = m_region.ContentRoot;
            rt.GetWorldCorners(m_corners);

            Vector2 min = space.InverseTransformPoint(m_corners[0]);
            Vector2 max = min;
            for (int i = 1; i < 4; i++)
            {
                Vector2 p = space.InverseTransformPoint(m_corners[i]);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return new Rect(min, max - min);
        }

        //!
        //! The rect of a floating frame in the local space of the region. It is calculated from the
        //! position and size of the frame and ignores its scale, so the scale feedback does not
        //! change the layout.
        //!
        private static Rect GetFrameRect(RectTransform frame)
        {
            return new Rect((Vector2)frame.localPosition + frame.rect.min, frame.rect.size);
        }

        //! Like GetFrameRect, for the drag handle inside the frame.
        private Rect GetHandleRect(Entry entry)
        {
            entry.handle.GetWorldCorners(m_corners);

            Vector2 min = entry.frame.InverseTransformPoint(m_corners[0]);
            Vector2 max = min;
            for (int i = 1; i < 4; i++)
            {
                Vector2 p = entry.frame.InverseTransformPoint(m_corners[i]);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return new Rect((Vector2)entry.frame.localPosition + min, max - min);
        }

        private static Rect Union(Rect a, Rect b)
        {
            Vector2 min = Vector2.Min(a.min, b.min);
            Vector2 max = Vector2.Max(a.max, b.max);
            return new Rect(min, max - min);
        }

        private static Vector2 Normalize(Vector2 point, Rect bounds)
        {
            return new Vector2(
                bounds.width > 0f ? (point.x - bounds.xMin) / bounds.width : 0.5f,
                bounds.height > 0f ? (point.y - bounds.yMin) / bounds.height : 0.5f);
        }

        private Entry Find(RectTransform frame)
        {
            foreach (Entry entry in m_entries)
            {
                if (entry.frame == frame)
                    return entry;
            }
            return null;
        }

        private bool TrySubscribeManager()
        {
            if (m_manager != null)
                return true;

            Core core = FindAnyObjectByType<Core>();
            if (core == null)
                return false;

            m_manager = core.getManager<UIManager>();
            if (m_manager == null)
                return false;

            m_manager.windowPositionsResetRequested += OnPositionsResetRequested;
            return true;
        }
    }
}
