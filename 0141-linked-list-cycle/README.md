# 141. Linked List Cycle

**Difficulty:** Easy · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/linked-list-cycle/)

## Problem

Given the `head` of a linked list, determine whether following the `next` pointers ever leads back to a node already visited.

## Approach

Floyd's cycle detection (slow and fast pointers):

1. Both pointers start at `head`. On each step, `slow` moves one node and `fast` moves two.
2. If there is no cycle, `fast` reaches the end of the list, so return `false`.
3. If there is a cycle, both pointers end up inside it. The gap between them shrinks by one node per step, so they eventually meet and the answer is `true`.

## Complexity

- **Time:** O(n)
- **Space:** O(1)
