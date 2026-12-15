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

//! @file "FloatingLayoutSolver.cs"
//! @brief Pure calculation of the layout rules of floating windows (push out, constrained move, inside check).
//! @author Thomas Krüger
//! @version 0
//! @date 15.12.2026

using System.Collections.Generic;
using UnityEngine;

namespace tracer
{
    //!
    //! Pure calculation without Unity objects. All rects are in one common coordinate space.
    //!
    public static class FloatingLayoutSolver
    {
        //! Tolerance for touching edges and rounding errors (in units of the common space).
        private const float c_epsilon = 0.01f;
        //! Upper limit of the push out iterations.
        private const int c_maxIterations = 32;

        //!
        //! Smallest shift that moves a rect out of all obstacles and keeps it inside the bounds.
        //! If that is not possible, the shift with the least remaining overlap is returned.
        //!
        public static Vector2 PushOut(Rect moving, IReadOnlyList<Rect> obstacles, Rect bounds)
        {
            return PushOut(moving, obstacles, bounds, out bool _);
        }

        //!
        //! Like PushOut, additionally tells whether the result is free of overlaps.
        //!
        public static Vector2 PushOut(Rect moving, IReadOnlyList<Rect> obstacles, Rect bounds, out bool resolved)
        {
            Rect current = ClampInside(moving, bounds);

            for (int i = 0; i < c_maxIterations; i++)
            {
                float currentOverlap = TotalOverlap(current, obstacles);
                if (currentOverlap <= 0f)
                    break;

                bool found = false;
                Rect best = current;
                float bestOverlap = float.MaxValue;
                float bestDistance = float.MaxValue;

                foreach (Rect obstacle in obstacles)
                {
                    if (!Overlaps(current, obstacle))
                        continue;

                    for (int c = 0; c < 4; c++)
                    {
                        Rect candidate = ClampInside(Shifted(current, obstacle, c), bounds);
                        float overlap = TotalOverlap(candidate, obstacles);
                        float distance = (candidate.position - moving.position).sqrMagnitude;
                        if (overlap < bestOverlap - 0.0001f
                            || (Mathf.Abs(overlap - bestOverlap) <= 0.0001f && distance < bestDistance))
                        {
                            found = true;
                            best = candidate;
                            bestOverlap = overlap;
                            bestDistance = distance;
                        }
                    }
                }

                // no candidate reduces the overlap: there is no free place
                if (!found || bestOverlap >= currentOverlap - 0.0001f)
                    break;

                current = best;
            }

            resolved = TotalOverlap(current, obstacles) <= 0f;
            return current.position - moving.position;
        }

        //!
        //! The movement that is allowed for a desired movement. Obstacles are not entered,
        //! the rect slides along them (the axes are handled separately).
        //! Obstacles that already overlap the rect never block a movement away from them.
        //!
        public static Vector2 ConstrainMove(Rect current, Vector2 delta, IReadOnlyList<Rect> obstacles)
        {
            float dx = ConstrainAxis(current, delta.x, obstacles, true);
            Rect moved = new Rect(current.x + dx, current.y, current.width, current.height);
            float dy = ConstrainAxis(moved, delta.y, obstacles, false);
            return new Vector2(dx, dy);
        }

        //!
        //! True if the rect is completely inside the bounds.
        //!
        public static bool IsFullyInside(Rect r, Rect bounds)
        {
            return r.xMin >= bounds.xMin - c_epsilon
                && r.xMax <= bounds.xMax + c_epsilon
                && r.yMin >= bounds.yMin - c_epsilon
                && r.yMax <= bounds.yMax + c_epsilon;
        }

        private static float ConstrainAxis(Rect r, float d, IReadOnlyList<Rect> obstacles, bool horizontal)
        {
            if (Mathf.Abs(d) < 0.00001f)
                return 0f;

            float allowed = d;
            foreach (Rect o in obstacles)
            {
                if (horizontal)
                {
                    // only obstacles in the way, seen along the other axis
                    if (r.yMin >= o.yMax - c_epsilon || r.yMax <= o.yMin + c_epsilon)
                        continue;
                    if (d > 0f && o.xMin >= r.xMax - c_epsilon)
                        allowed = Mathf.Min(allowed, Mathf.Max(0f, o.xMin - r.xMax));
                    else if (d < 0f && o.xMax <= r.xMin + c_epsilon)
                        allowed = Mathf.Max(allowed, Mathf.Min(0f, o.xMax - r.xMin));
                }
                else
                {
                    if (r.xMin >= o.xMax - c_epsilon || r.xMax <= o.xMin + c_epsilon)
                        continue;
                    if (d > 0f && o.yMin >= r.yMax - c_epsilon)
                        allowed = Mathf.Min(allowed, Mathf.Max(0f, o.yMin - r.yMax));
                    else if (d < 0f && o.yMax <= r.yMin + c_epsilon)
                        allowed = Mathf.Max(allowed, Mathf.Min(0f, o.yMax - r.yMin));
                }
            }
            return allowed;
        }

        //! The rect moved so that it touches the obstacle on one side (0 left, 1 right, 2 below, 3 above).
        private static Rect Shifted(Rect r, Rect o, int side)
        {
            switch (side)
            {
                case 0: return new Rect(o.xMin - r.width, r.y, r.width, r.height);
                case 1: return new Rect(o.xMax, r.y, r.width, r.height);
                case 2: return new Rect(r.x, o.yMin - r.height, r.width, r.height);
                default: return new Rect(r.x, o.yMax, r.width, r.height);
            }
        }

        //! Moves the rect inside the bounds. A rect larger than the bounds is aligned to the lower left.
        private static Rect ClampInside(Rect r, Rect bounds)
        {
            float x = r.width > bounds.width ? bounds.xMin : Mathf.Clamp(r.x, bounds.xMin, bounds.xMax - r.width);
            float y = r.height > bounds.height ? bounds.yMin : Mathf.Clamp(r.y, bounds.yMin, bounds.yMax - r.height);
            return new Rect(x, y, r.width, r.height);
        }

        private static bool Overlaps(Rect a, Rect b)
        {
            return a.xMin < b.xMax - c_epsilon && a.xMax > b.xMin + c_epsilon
                && a.yMin < b.yMax - c_epsilon && a.yMax > b.yMin + c_epsilon;
        }

        private static float TotalOverlap(Rect r, IReadOnlyList<Rect> obstacles)
        {
            float sum = 0f;
            foreach (Rect o in obstacles)
            {
                if (!Overlaps(r, o))
                    continue;
                float w = Mathf.Min(r.xMax, o.xMax) - Mathf.Max(r.xMin, o.xMin);
                float h = Mathf.Min(r.yMax, o.yMax) - Mathf.Max(r.yMin, o.yMin);
                sum += w * h;
            }
            return sum;
        }
    }
}
