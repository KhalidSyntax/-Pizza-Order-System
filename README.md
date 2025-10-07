# 🍕 Pizza Order System

**A simple and interactive Windows Forms application for ordering pizza with customizable options.**

---

## 🧾 Description

The **Pizza Order System** is a C# Windows Forms application that allows users to easily create and confirm a pizza order.
Users can select pizza size, crust type, and toppings, choose whether to eat in or take out, and see the total price update dynamically.

---

## 🏗️ Project Structure

```
📁 Pizza Project
│
├── 📄 App.config
├── 🪟 frmMain.cs
├── 🪟 frmPizzaOrder.cs
└── 💻 Program.cs
```

---

## ⚙️ Features

✅ Choose **Pizza Size** (Small / Medium / Large)
✅ Select **Crust Type** (Thin / Thick)
✅ Add multiple **Toppings** (Cheese, Onion, Mushrooms, Olives, Tomatoes, Peppers)
✅ Choose **Where to Eat** (Eat In / Take Out)
✅ See **Live Price Updates** as you customize your order
✅ Confirm or Reset your order with a single click

---

## 🪄 How It Works

1. Click **“Order Pizza”** in the main window.
2. Select your desired options:

   * Size
   * Crust Type
   * Toppings
   * Eat In / Take Out
3. Adjust the **quantity** using the numeric field.
4. Click **“Order”** to confirm or **“Reset”** to start again.
5. The system automatically calculates the **total price**.

---

## 💡 Code Highlights

* **Event-driven logic:** Each checkbox and radio button triggers UI and price updates instantly.
* **Dynamic price calculation:**

  ```csharp
  float CalculateTotalPrice() {
      return (GetSelectedSizePrice() + GetSelectedCrutPrice() + CalculateToppingsPrice()) 
             * (float)(numTotalNumber.Value);
  }
  ```
* **Real-time UI updates** ensure smooth user experience.

---

## 🧰 Technologies Used

* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **IDE:** Visual Studio

---

## 📸 Application Preview

**🏠 Main Window**
![Main Form](Images/MainForm.png)

**🍕 Pizza Order Window**
![Pizza Order Form](Images/PizzaOrderForm.png)

---

## 🧑‍💻 Author

**👨‍💻 Name:** Khaled Amri
**🔗 LinkedIn:** [linkedin.com/in/khalidamri](https://www.linkedin.com/in/khalidamri/)
**💻 GitHub:** [github.com/KhalidSyntax](https://github.com/KhalidSyntax)

---

## 📦 How to Run

1. Open the project in **Visual Studio**.
2. Build the solution (`Ctrl + Shift + B`).
3. Run the application (`F5`).
4. Enjoy your pizza ordering experience! 🍕

---

> 🧡 *This project is a learning exercise to practice Windows Forms, event handling, and UI logic in C#.*
