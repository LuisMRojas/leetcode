# 206. Reverse Linked List

**Difficulty:** Easy · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/reverse-linked-list/)

## Problem

Given the `head` of a singly linked list, reverse the list and return its new head.

## Approach

Iterative reversal with `prev` (the part already reversed) and `current` (the node being processed). For each node:

1. Save `current.next` so the rest of the list isn't lost.
2. Point `current.next` back to `prev`.
3. Advance `prev` to `current`, and `current` to the saved node.

When `current` is `null`, `prev` is the new head. An empty list returns `null`.

## Complexity

- **Time:** O(n)
- **Space:** O(1)
