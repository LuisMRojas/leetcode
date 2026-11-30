# 21. Merge Two Sorted Lists

**Difficulty:** Easy · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/merge-two-sorted-lists/)

## Problem

Given the heads of two sorted linked lists, merge them into one sorted list by relinking the original nodes, and return its head.

## Approach

Dummy node and tail pointer:

1. Create a `dummy` node before the merged list, so the first node needs no special case. `tail` marks the last merged node.
2. While both lists have nodes, link the smaller one after `tail` and advance that list. Ties take from `list1`.
3. When one list runs out, attach the rest of the other with `list1 ?? list2`; it is already sorted.
4. Return `dummy.next`, the real head. If both lists are empty, it is `null`.

## Complexity

With `n` and `m` nodes in the lists:

- **Time:** O(n + m)
- **Space:** O(1) — the original nodes are reused
