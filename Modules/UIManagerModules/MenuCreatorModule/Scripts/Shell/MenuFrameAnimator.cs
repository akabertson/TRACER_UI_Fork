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

//! @file "MenuFrameAnimator.cs"
//! @brief Animations of a menu frame: closing and the feedback for a frame that is dragged out of the screen.
//! @author Thomas Krüger
//! @version 0
//! @date 16.12.2026

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace tracer
{
    //!
    //! Sits on a menu frame (MenuFrame prefab and its variants). Plays the closing animation and the
    //! out-of-screen feedback. Everything is optional: a frame without this component closes at once.
    //!
    //! Closing (total time = Close Duration, at most 0.5 s):
    //!  1. the scroll view is closed from the bottom upwards (scrollbars and scrolling are switched off),
    //!  2. the title bar closes horizontally towards the close button (the title text is truncated),
    //!  3. the close button scales to 0.
    //! Requirements in the prefab: the ScrollView is anchored stretch/stretch, the title bar is anchored
    //! top/stretch, the close button sits inside the title bar.
    //!
    public class MenuFrameAnimator : MonoBehaviour
    {
        //! How a frame shows that it will be closed when it is released.
        public enum OutOfBoundsFeedback
        {
            None, Fade, ScaleWiggle
        }

        //! Maximum duration of every animation in seconds.
        private const float c_maxDuration = 0.5f;
        //! Share of the close duration used by the three closing phases.
        private const float c_scrollShare = 0.5f;
        private const float c_barShare = 0.3f;

        [SerializeField] private MenuCanvasView m_view;
        [SerializeField] private RectTransform m_titleBar;        // Panel_Menu, contains title and close button

        [Header("Closing behaviour")]
        [SerializeField] private bool m_animateClosing = true;
        [SerializeField, Range(0f, c_maxDuration)] private float m_closeDuration = 0.35f;

        [Header("Feedback when dragged out of the screen")]
        [SerializeField] private OutOfBoundsFeedback m_feedback = OutOfBoundsFeedback.Fade;
        [SerializeField, Range(0f, 1f)] private float m_feedbackAlpha = 0.2f;
        [SerializeField, Range(0.5f, 1f)] private float m_feedbackScale = 0.85f;
        [SerializeField, Range(0.01f, c_maxDuration)] private float m_feedbackDuration = 0.2f;

        private CanvasGroup m_group;
        private Coroutine m_closing;
        private Action m_onClosed;
        private bool m_isClosing = false;
        private bool m_warnTarget = false;
        private float m_warnProgress = 0f;
        private bool m_warned = false;

        //!
        //! Plays the closing animation.
        //! @param onDone Called when the animation has finished (or when the frame is deactivated meanwhile).
        //! @return False if there is nothing to play (switched off, references missing, frame inactive).
        //!
        public bool TryPlayClosing(Action onDone)
        {
            if (!m_animateClosing || m_isClosing || !isActiveAndEnabled)
                return false;

            if (m_view == null || m_view.ScrollRect == null || m_view.CloseButton == null || m_view.Title == null || m_titleBar == null)
            {
                if (!m_warned)
                {
                    m_warned = true;
                    Helpers.Log("MenuFrameAnimator on '" + name + "' has empty references. The frame closes without animation.", Helpers.logMsgType.WARNING);
                }
                return false;
            }

            m_isClosing = true;
            m_onClosed = onDone;
            m_closing = StartCoroutine(ClosingRoutine());
            return true;
        }

        //!
        //! Stops the closing animation. The callback is not called.
        //!
        public void StopClosing()
        {
            if (m_closing != null)
                StopCoroutine(m_closing);
            m_closing = null;
            m_onClosed = null;
            m_isClosing = false;
        }

        //!
        //! Shows or hides the out-of-screen feedback. It always runs back to its start,
        //! it never stays in an intermediate state.
        //!
        public void SetOutOfBoundsWarning(bool warning)
        {
            m_warnTarget = warning;
        }

        private void Update()
        {
            if (m_isClosing || m_feedback == OutOfBoundsFeedback.None)
                return;

            float target = m_warnTarget ? 1f : 0f;
            if (Mathf.Approximately(m_warnProgress, target))
                return;

            float duration = Mathf.Max(0.01f, Mathf.Min(m_feedbackDuration, c_maxDuration));
            m_warnProgress = Mathf.MoveTowards(m_warnProgress, target, Time.unscaledDeltaTime / duration);
            ApplyFeedback();
        }

        private void OnDisable()
        {
            // a deactivated frame cannot run its animation: finish at once, so the menu does not stay open
            if (m_closing != null)
            {
                Action onDone = m_onClosed;
                StopClosing();
                onDone?.Invoke();
            }
        }

        private void ApplyFeedback()
        {
            if (m_feedback == OutOfBoundsFeedback.Fade)
            {
                GetGroup().alpha = Mathf.Lerp(1f, m_feedbackAlpha, m_warnProgress);
            }
            else if (m_feedback == OutOfBoundsFeedback.ScaleWiggle)
            {
                // ease out back: shrinks a bit too far and bounces back, in both directions
                float k = EaseOutBack(m_warnProgress);
                transform.localScale = Vector3.LerpUnclamped(Vector3.one, Vector3.one * m_feedbackScale, k);
            }
        }

        private IEnumerator ClosingRoutine()
        {
            float total = Mathf.Clamp(m_closeDuration, 0f, c_maxDuration);

            // nothing can be used while the frame closes
            CanvasGroup group = GetGroup();
            group.interactable = false;
            group.blocksRaycasts = false;

            ScrollRect scrollRect = m_view.ScrollRect;
            RectTransform scrollView = (RectTransform)scrollRect.transform;
            RectTransform closeButton = (RectTransform)m_view.CloseButton.transform;

            scrollRect.enabled = false;
            if (scrollRect.verticalScrollbar != null)
                scrollRect.verticalScrollbar.gameObject.SetActive(false);
            if (scrollRect.horizontalScrollbar != null)
                scrollRect.horizontalScrollbar.gameObject.SetActive(false);
            m_view.Title.textOverflowMode = TextOverflowModes.Truncate;

            // 1. scroll view: its lower edge moves up until it has no height
            Vector2 scrollOffset = scrollView.offsetMin;
            float scrollHeight = Mathf.Max(0f, scrollView.rect.height);
            yield return Animate(total * c_scrollShare, t =>
            {
                scrollView.offsetMin = new Vector2(scrollOffset.x, scrollOffset.y + scrollHeight * t);
            });
            scrollView.gameObject.SetActive(false);

            // 2. title bar: its left edge moves to the close button
            Vector2 barOffset = m_titleBar.offsetMin;
            float travel = Mathf.Max(0f, m_titleBar.rect.width - closeButton.rect.width);
            yield return Animate(total * c_barShare, t =>
            {
                m_titleBar.offsetMin = new Vector2(barOffset.x + travel * t, barOffset.y);
            });

            // 3. close button: scales to 0
            Vector3 buttonScale = closeButton.localScale;
            yield return Animate(total * (1f - c_scrollShare - c_barShare), t =>
            {
                closeButton.localScale = Vector3.Lerp(buttonScale, Vector3.zero, t);
            });

            Action onDone = m_onClosed;
            m_closing = null;
            m_onClosed = null;
            m_isClosing = false;
            onDone?.Invoke();
        }

        //! Calls apply with a smoothed value from 0 to 1 over the duration (unscaled time).
        private static IEnumerator Animate(float duration, Action<float> apply)
        {
            if (duration > 0f)
            {
                float time = 0f;
                while (time < duration)
                {
                    time += Time.unscaledDeltaTime;
                    apply(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / duration)));
                    yield return null;
                }
            }
            apply(1f);
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float p = t - 1f;
            return 1f + c3 * p * p * p + c1 * p * p;
        }

        //! The CanvasGroup is created when it is needed (the prefab does not need one).
        private CanvasGroup GetGroup()
        {
            if (m_group == null)
            {
                m_group = GetComponent<CanvasGroup>();
                if (m_group == null)
                    m_group = gameObject.AddComponent<CanvasGroup>();
            }
            return m_group;
        }
    }
}
