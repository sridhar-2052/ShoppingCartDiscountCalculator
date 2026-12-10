BY Sridhar SS / IT:
# Module 8: Unit Testing

## Project: Shopping Cart Discount Calculator

### Objective
Develop a discount calculator for an e-commerce application and verify its 
functionality using xUnit unit tests.

### Technologies Used
- C#
- .NET 10
- xUnit
- Visual Studio Insiders

### Project Structure
- **ShoppingApp** – Class Library containing the DiscountCalculator class.
- **ShoppingApp.Tests** – xUnit test project containing unit test cases.

### DiscountCalculator Functionality
The CalculateFinalPrice method:
- Calculates the final price after applying a percentage discount.
- Rejects negative original prices.
- Rejects discounts below 0% or above 100%.

### Unit Test Cases

| Test Case | Expected Result |
|---|---|
| 10% discount on 1000 | 900 |
| Zero discount on 1000 | 1000 |
| Discount greater than 100% | ArgumentException |
| Negative original price | ArgumentException |

### How to Run the Tests
1. Open ShoppingCartDiscountCalculator.sln in Visual Studio.
2. Open Test Explorer.
3. Select Run All Tests.
4. Verify that all four tests pass.

Alternatively, run `dotnet test` from the solution folder using the terminal.

### Expected Result
All four unit tests should pass successfully.

### Conclusion
The Shopping Cart Discount Calculator was implemented and tested successfully using xUnit. 
The tests verify valid discount calculations and exception handling for invalid inputs.