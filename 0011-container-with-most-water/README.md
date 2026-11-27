# 11. Container With Most Water

**Difficulty:** Medium · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/container-with-most-water/)

## Problem

Given an array `height` where each value is the height of a vertical line at position `i`, pick two lines that, together with the x-axis, form the container holding the most water. Return that maximum amount.

## Approach

Two pointers starting at both ends:

1. The water between `left` and `right` is `width × shorter line` = `(right - left) * Math.Min(height[left], height[right])`. Keep the best value.
2. Move the pointer at the **shorter** line inward.

Why the shorter one? The area is limited by the shorter line. Moving the taller line inward can only shrink the width without ever raising that limit, so it can never produce a bigger area. Moving the shorter line is the only move that might find a taller line and a better container.

Example: `[1,8,6,2,5,4,8,3,7]` → lines at index 1 (height 8) and 8 (height 7) give `7 × 7 = 49`.

## Complexity

- **Time:** O(n) — each step moves one pointer, so at most `n` steps
- **Space:** O(1)
