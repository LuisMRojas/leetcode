# 238. Product of Array Except Self

**Difficulty:** Medium · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/product-of-array-except-self/)

## Problem

Given an integer array `nums`, return an array `answer` where `answer[i]` is the product of every element of `nums` except `nums[i]`. It must run in O(n) time and **without using division**.

**Follow-up:** solve it with O(1) extra space (the output array doesn't count).

## Approach

Prefix and suffix products: `answer[i]` = (product of everything to the **left** of `i`) × (product of everything to the **right** of `i`).

1. **Left pass:** walk forward with a running product `left` (starting at `1`). Store it in `result[i]` *before* multiplying in `nums[i]`, so `result[i]` holds the product of everything before `i`.
2. **Right pass:** walk backward with a running product `right` (starting at `1`). Multiply it into `result[i]` before multiplying in `nums[i]`, adding the product of everything after `i`.

Example: `nums = [1,2,3,4]`

| i | left product | right product | result |
|---|---|---|---|
| 0 | 1 | 2·3·4 = 24 | 24 |
| 1 | 1 | 3·4 = 12 | 12 |
| 2 | 1·2 = 2 | 4 | 8 |
| 3 | 1·2·3 = 6 | 1 | 6 |

## Complexity

- **Time:** O(n) — two passes
- **Space:** O(1) extra — only `left` and `right` besides the output array, so it meets the follow-up
