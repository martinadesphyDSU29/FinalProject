STOCKY is a simple inventory management application that I created for my Object-Oriented Design final project.

I got the idea from someone I know who owns a small business. They use QuickBooks for their main inventory but still use Excel to keep track of things like office supplies, work shirts, cleaning supplies, and tools.

I wanted to create something that could make keeping track of these items easier without having to deal with Excel formulas and macros.

Features
- Add Item: Add new items to the inventory.
- Remove Item: Remove a certain quantity of an item.
- View Inventory: View all available items.
- Search Item: Find items by category, name, or ID.
- Record Purchase: Update the quantity and purchase date of an item.
- Check Restock: See which items are running low.
- Activity Log: Keep track of inventory changes.
- Clear Inventory: Clear all items from the inventory.

Object-Oriented Programming Concepts
- Encapsulation: Keeping inventory data and functions organized within classes.
- Inheritance: The three inventory categories inherit from the InventoryItem class.
- Abstraction: Using an abstract InventoryItem class for properties that all items share.
- Polymorphism: Using the GetItemCategory() method differently depending on the item category.

I separated my project into three main folders to keep my code organized.

Models: Contains the inventory item classes.
Managers: Handles inventory operations, activity logs, and saving data.
Forms: Contains the different Windows Forms used in the application.

Challenges:
Some of the challenges I encountered were connecting the different Windows Forms, passing inventory data between forms, validating user inputs, and making sure the data was saved properly.
There was a lot of trial and error, but I was able to learn more about C#, Windows Forms, and how different classes work together.

