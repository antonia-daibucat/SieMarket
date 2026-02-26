In this project, I implemented the SieMarket online store logic using C# and Razor Pages, focusing on keeping a clear structure between the data models and the application logic.
I designed the Item and Order classes to manage products and transactions, including the 10% discount rule for orders over 500€.
For data processing, I used LINQ because it felt like the most efficient way to calculate totals and extract statistics.
I specifically chose to implement the GetTopSpender and GetPopularProducts methods as static methods because they analyze the entire list of orders globally,
rather than referring to one specific order, which seemed more logical from an object-oriented design perspective.
