# 3. Longest Substring Without Repeating Characters

**Difficulty:** Medium · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/longest-substring-without-repeating-characters/)

## Problem

Given a string `s`, find the length of the longest substring (contiguous characters) that has no repeated characters.

## Approach

Sliding window with a `HashSet<char>` holding the characters currently inside the window `[left, right]`:

1. Move `right` forward one character at a time.
2. If `s[right]` is already in the window, shrink the window from the left (remove `s[left]`, `left++`) until the duplicate is gone.
3. Add `s[right]` and update `best` with the window size `right - left + 1`.

Example: `"abcabcbb"` → the window grows to `"abc"` (length 3); every later window also tops out at 3.

## Complexity

- **Time:** O(n) — each character is added and removed from the set at most once
- **Space:** O(min(n, m)) — the set holds at most the distinct characters in the window (`m` = size of the character set)
