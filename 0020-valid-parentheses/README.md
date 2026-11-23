# 20. Valid Parentheses

**Difficulty:** Easy · **Language:** C# · [View on LeetCode](https://leetcode.com/problems/valid-parentheses/)

## Problem

Given a string `s` containing only `(`, `)`, `{`, `}`, `[` and `]`, determine if it is valid: every open bracket must be closed by the same type of bracket, in the correct order.

## Approach

Stack:

- Push every opening bracket onto a `Stack<char>`.
- For a closing bracket, the most recent unclosed opening bracket (the top of the stack) must be its match. A `Dictionary` maps each closing bracket to its opening one (`')' → '('`). If the stack is empty or the popped bracket doesn't match, the string is invalid.
- At the end the stack must be empty; otherwise some brackets were never closed.

Example: `"([)]"` → push `(`, push `[`, then `)` pops `[` → mismatch → `false`.

## Complexity

- **Time:** O(n)
- **Space:** O(n) — the stack in the worst case (all opening brackets)
