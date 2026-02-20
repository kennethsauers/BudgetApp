# Fake Data Generator

## Overview
The application includes a comprehensive fake data generator that simulates a realistic household budget over 3 months.

## Configuration

Set `UseFakeData` to `true` in `appsettings.json`:

```json
{
  "UseFakeData": true
}
```

Set to `false` or omit for minimal seed data (2 accounts, 5 categories).

## Generated Data

### Accounts (4)
1. **Main Checking** - $2,500 starting balance
2. **Emergency Fund** (Savings) - $10,000 starting balance
3. **Credit Card** - $0 starting balance
4. **Cash Wallet** - $200 starting balance

### Categories (15)

**Income (3):**
- Salary
- Freelance
- Investment Returns

**Expenses (12):**
- Rent/Mortgage
- Groceries
- Utilities
- Gas/Transportation
- Dining Out
- Entertainment
- Healthcare
- Insurance
- Shopping
- Subscriptions
- Phone/Internet
- Gym/Fitness

### Transactions (150+)

Generated for the last 3 months with realistic patterns:

#### Monthly Income
- **Salary**: $4,500 (1st of each month)
- **Freelance**: $800 (occasional, mid-month)

#### Monthly Fixed Expenses
- **Rent**: $1,500 (1st)
- **Utilities**: $150 (5th)
- **Insurance**: $200 (10th)
- **Phone/Internet**: $85 (12th)
- **Gym**: $50 (15th)
- **Netflix**: $15 (8th)
- **Spotify**: $12 (8th)

#### Variable Expenses
- **Groceries**: ~$120-150 weekly (4x per month)
- **Gas**: $45 (2-3x per month)
- **Dining Out**: $25-75 (5-7x per month)
- **Entertainment**: $35 (2-3x per month)
- **Shopping**: $150 (occasional)
- **Healthcare**: $75 (occasional)

#### Transfers
- **Savings Transfer**: $500 monthly (checking → savings)
- **Credit Card Payment**: $800 monthly (checking → credit card)

## Realistic Patterns

The fake data simulates:
- Regular monthly income (salary)
- Occasional income (freelance)
- Fixed monthly bills on specific dates
- Variable expenses with realistic frequency
- Weekly grocery shopping
- Multiple gas fill-ups per month
- Frequent dining out
- Subscription services
- Monthly savings habit
- Credit card usage and payment

## Total Activity

Over 3 months:
- **Total Income**: ~$14,300
- **Total Expenses**: ~$9,500
- **Net Savings**: ~$4,800
- **Transaction Count**: 150+

## Use Cases

Perfect for:
- Testing the dashboard with realistic data
- Demonstrating the application to stakeholders
- Development and debugging with meaningful data
- Understanding typical household budget patterns
- Training users on the system

## Disabling Fake Data

To use minimal seed data instead:
1. Set `"UseFakeData": false` in appsettings.json
2. Delete the database
3. Restart the application

This will create only:
- 2 accounts (Checking, Savings)
- 5 basic categories
- No transactions
