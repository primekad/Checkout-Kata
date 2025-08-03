# Checkout Kata

C# implementation of the supermarket checkout kata with flexible pricing rules.

## Problem
Implement a checkout system where items (A, B, C, D) have individual prices and bulk discounts:

| SKU | Unit Price | Special Price |
|-----|------------|---------------|
| A   | 50         | 3 for 130     |
| B   | 30         | 2 for 45      |
| C   | 20         | -             |
| D   | 15         | -             |

## Solution
- **Strategy Pattern** for flexible pricing rules
- **Dependency Injection** for testability

## Commits
- Provided commit labels [RED],[GREEN],[REFACTOR] to show the outcome of the current cycle in each tdd step only to make it easy to follow via commits


## Potential Improvements
- The integer type is not ideal for money calculations. An improvement will be to change the type to decimal for better precision
- In future we could use a Factory class for creating/selecting the right strategy/pricing rule and decouple it from the StoreItem class
- IStore can be further enhanced to support an actual repository pattern for better integration with real-world datastores
