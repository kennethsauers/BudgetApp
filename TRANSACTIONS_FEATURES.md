# Advanced Transactions Features

## Overview
The Transactions page provides comprehensive filtering, sorting, and export capabilities for managing and analyzing your financial transactions.

## Features

### 1. Advanced Filtering

**Filter by Transaction Type:**
- All Types
- Income
- Expense
- Transfer

**Filter by Account:**
- Select any account to view only transactions for that account
- "All Accounts" shows transactions across all accounts

**Filter by Category:**
- Select any category to view only transactions in that category
- "All Categories" shows all transactions

**Filter by Source:**
- Web - Transactions created via web interface
- WhatsApp - Transactions created via WhatsApp
- MCP - Transactions created via MCP tools

**Date Range Filter:**
- From Date: Set the start date for the range
- To Date: Set the end date for the range
- Leave blank to include all dates

**Amount Range Filter:**
- Min Amount: Show only transactions above this amount
- Max Amount: Show only transactions below this amount
- Filters by absolute value (ignores +/-)

**Description Search:**
- Search for text within transaction descriptions
- Case-insensitive search

### 2. Summary Statistics

Real-time statistics based on filtered results:
- **Total Transactions**: Count of filtered transactions
- **Total Income**: Sum of all positive amounts
- **Total Expenses**: Sum of all negative amounts (shown as positive)
- **Net Amount**: Income minus Expenses

### 3. Sorting

Click on column headers to sort:
- **Date**: Sort by transaction date
- **Amount**: Sort by transaction amount
- **Category**: Sort alphabetically by category name
- **Account**: Sort alphabetically by account name

Click again to reverse sort order (ascending/descending).
Sort indicator (▲/▼) shows current sort direction.

### 4. CSV Export

**Export Button:**
- Exports all currently filtered transactions to CSV
- Filename format: `transactions_YYYYMMDD_HHMMSS.csv`
- Automatically downloads to your browser's download folder

**CSV Format:**
```csv
Date,Description,Category,Account,Type,Amount,Source
2026-02-20,"Grocery Shopping","Groceries","Main Checking","Expense","-120.00","Web"
2026-02-01,"Monthly Salary","Salary","Main Checking","Income","4500.00","Web"
```

**CSV Features:**
- Includes all visible columns
- Properly escaped quotes in descriptions
- Date format: YYYY-MM-DD
- Amount includes sign (negative for expenses)
- Compatible with Excel, Google Sheets, and other spreadsheet software

### 5. Transaction Management

**Actions per Transaction:**
- **Edit** (pencil icon): Modify transaction details
- **Delete** (trash icon): Remove transaction with confirmation

**Quick Add:**
- "Add Transaction" button in card header
- Navigates to transaction creation form

### 6. Display Features

**Color Coding:**
- Income: Green badge and text
- Expense: Red badge and text
- Transfer: Blue badge

**Amount Display:**
- Negative amounts shown as: -$100.00
- Positive amounts shown as: $100.00
- Color coded (red for negative, green for positive)

**Responsive Table:**
- Scrollable on small screens
- Maintains readability on all devices

## Usage Examples

### Example 1: View All Expenses in January
1. Set "Transaction Type" to "Expense"
2. Set "From Date" to "2026-01-01"
3. Set "To Date" to "2026-01-31"
4. Click "Apply Filters"

### Example 2: Find Large Transactions
1. Set "Min Amount" to "500"
2. Click "Apply Filters"
3. Review all transactions over $500

### Example 3: Export Grocery Spending
1. Set "Category" to "Groceries"
2. Click "Apply Filters"
3. Click "Export to CSV"
4. Open in Excel to analyze

### Example 4: Review WhatsApp Transactions
1. Set "Source" to "WhatsApp"
2. Click "Apply Filters"
3. Review all transactions created via WhatsApp

### Example 5: Search for Specific Vendor
1. Enter vendor name in "Search Description"
2. Click "Apply Filters"
3. View all transactions mentioning that vendor

## Tips

- **Combine Filters**: Use multiple filters together for precise results
- **Clear Filters**: Use "Clear" button to reset all filters
- **Sort Before Export**: Sort data before exporting to CSV for organized reports
- **Date Ranges**: Use date ranges for monthly or quarterly reports
- **Amount Filters**: Find outliers or unusual transactions with amount filters

## Navigation

Access the Transactions page from:
- Navigation menu: "Transactions" link
- Dashboard: Click on any transaction to edit
- Direct URL: `/transactions`

## Performance

- Filters are applied client-side for instant results
- All transactions loaded once on page load
- Sorting and filtering are instantaneous
- CSV export processes in browser (no server round-trip)
