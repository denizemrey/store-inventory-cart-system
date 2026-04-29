\# Store Inventory and Cart Management System



A console-based store inventory and cart management system developed with C#.



The project includes product catalog management, customer cart operations, admin-based stock management, invoice generation, and JSON-based data persistence.



\## Features



\- Customer and admin login flow

\- Product catalog display

\- Add products to cart

\- Remove products from cart

\- Stock control

\- Admin panel for updating stock quantities

\- Dynamic invoice / cart summary generation

\- JSON-based product data persistence

\- Input validation for invalid user entries



\## Technologies Used



\- C#

\- .NET Console App

\- System.Text.Json

\- List

\- Dictionary

\- File read/write operations



\## Project Structure



\- Urun: Represents a product with name, price, and stock quantity.

\- MusteriPaneli: Handles customer cart operations.

\- AdminPaneli: Handles admin stock management operations.

\- SepeteEkle: Adds a product to the cart and decreases stock.

\- SepettenCikar: Removes a product from the cart and restores stock.

\- FaturaYazdir: Prints the cart summary and total amount.

\- UrunleriDosyadanOku: Reads product data from urunler.json.

\- UrunleriDosyayaKaydet: Saves updated product data to urunler.json.



\## Admin Login



Default admin password:



`1234`



\## How to Run



Clone or download the project, then run it with Visual Studio or the .NET CLI.



Using terminal:



`dotnet run`



When the application runs for the first time, it automatically creates an `urunler.json` file if it does not already exist.



\## Example Flow



1\. The application starts with a login menu.

2\. The user selects either customer login or admin login.

3\. Customers can view the catalog, add products to the cart, remove products from the cart, and print an invoice.

4\. Product stock decreases when an item is added to the cart.

5\. Product stock increases when an item is removed from the cart.

6\. Admin users can update product stock quantities.

7\. Updated product data is saved to `urunler.json`.



\## What I Learned



While building this project, I practiced:



\- Creating and using C# classes

\- Organizing code with methods

\- Working with List and Dictionary

\- Handling user input validation

\- Implementing stock and cart logic

\- Reading and writing JSON files

\- Building a simple role-based access flow



\## Future Improvements



\- Add product create/delete operations for admin users

\- Add order history

\- Add customer information

\- Add discount or VAT calculation

\- Split the code into separate files

\- Add unit tests

