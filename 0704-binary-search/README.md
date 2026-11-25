# 704. Binary Search

**Difficulty:** Easy · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/binary-search/)

## Problem

Given a sorted (ascending) array of integers `nums` and a `target`, return the index of `target` in `nums`, or `-1` if it isn't there. The algorithm must run in O(log n) time.

## Approach

Classic binary search with two pointers, `left` and `right`, that bound the part of the array where `target` could still be:

1. Look at the middle element `mid`.
2. If it's the target, return `mid`.
3. If it's smaller than the target, the target can only be to the right → `left = mid + 1`.
4. Otherwise it can only be to the left → `right = mid - 1`.
5. If the range becomes empty (`left > right`), the target isn't in the array → return `-1`.

`mid` is computed as `left + (right - left) / 2` instead of `(left + right) / 2` to avoid integer overflow when `left` and `right` are large.

## Complexity

- **Time:** O(log n) — the search range halves on every iteration
- **Space:** O(1)
