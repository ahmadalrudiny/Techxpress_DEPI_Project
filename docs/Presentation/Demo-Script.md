# TechXpress — Live Demo Script

**Team:** Ahmed Alaa El-Din Ahmed, Alaa Essam, Yostina Osama, Wesam Ashraf, Awad Karim

**Target duration:** 6–7 minutes  
**Local URL:** `http://localhost:5163`  
**Presentation mode:** Arabic RTL — 1440px desktop  
**Fallback:** recorded video + `docs/TechXpress-Presentation.pdf`

---

## 1. Before the Demo (10 minutes)

### Starting the Application
```powershell
cd "D:\Techxpress_DEPI_Project-develop v2\Techxpress_DEPI_Project-develop"
dotnet run --project TechXpress.Web
```
- Wait for the message `Now listening on: http://localhost:5163`.
- Make sure SQL Server is running and that the `TechXpressDb` database exists.
- Open the browser at `http://localhost:5163`, not HTTPS; the demo login is configured for HTTP.

### Accounts
| Role | Email | Password | Notes |
|---|---|---|---|
| Customer | `demo_ui_20261125@test.com` | `Demo@12345` | Wallet balance of **$500.00** |
| Admin | `admin@techxpress.com` | `Admin@123` | Analytics and expenses dashboard |
| Vendor | `vendor@techxpress.com` | `Vendor@123` | Demo Store shop and Anker products |

### Checklist
- [ ] The **My Wallet** page shows **$500.00**.
- [ ] Order **#22** appears in the customer's history with the status **Cancelled** (evidence of a previous refund).
- [ ] The admin dashboard shows confirmed sales of **$35.10**, a commission of **$3.51**, and expenses of **$2.00**.
- [ ] The three visible products — Anker PowerCore, Anker Cable, and Spigen Case — are in stock.
- [ ] There are no new pending demo orders left over from an earlier rehearsal; if there are, cancel them from the admin panel so the balance is restored.
- [ ] Pre-open the tabs: storefront, My Wallet, admin dashboard, admin orders, vendor panel.
- [ ] Hide any desktop notifications and set the browser zoom to 100%.
- [ ] Do not reload the page while moving to Stripe; the wallet demo does not need Stripe at all.

> **Important:** Do not run a real card purchase during the demo unless you are going to use the Stripe test card `4242 4242 4242 4242`. The main path in this scenario relies on the wallet balance only, so it needs no internet access or Stripe keys. You can optionally demonstrate **wallet top-up** with **$1.00** and then cancel the session before payment, or complete it with the test card and delete the transaction from the database after the demo.

---

## 2. Scene One — Customer and Wallet (0:00–0:45)

1. Open `http://localhost:5163/Account/Login`.
2. Sign in with the demo account.
3. From the top menu open **Profile → My Wallet**.
4. Say: "The customer can clearly see their wallet balance — 500 dollars — along with a ledger showing every movement: top-up, spend, refund, and admin adjustment."
5. Point to the **Quick Top-Up** options and the custom amount field, then mention that top-up is available at any time through Stripe from **$1 to $1,000**.
6. Point to order **#22** in the order history: "This is an earlier order that was cancelled, and its full value went back into the wallet."

**Message:** The balance is not a hidden number; it has a complete audit trail, and it can be topped up at any time without waiting for an order or a refund.

---

## 3. Scene Two — Browsing and Cart (0:45–1:30)

1. Go to **Products**.
2. Search for `Anker` or use the category filter.
3. Add to the cart:
   - **Anker PowerCore 10000mAh** — $29.00
   - **Anker USB-C Braided Cable 1m** — $9.00
   - **Spigen Protective Phone Case** — $15.00
4. Open the cart and show the total of **$53.00**.
5. Go to **Checkout**.

**Message:** All three products come from a single vendor (Demo Store), which makes the shipping explanation later easier.

---

## 4. Scene Three — Full Payment from the Wallet (1:30–2:30)

1. On the checkout page, select **Governorate: Cairo** from the drop-down list, then enter the shipping address:
   `Nasr City, Abbas El-Akkad Street`
2. Enable the **Use wallet balance** option.
3. Show that the **amount due becomes $0.00** and that the note about redirecting to Stripe disappears.
4. Click **Confirm Order**.
5. On the success page, show the new order number and the **Paid** status.
6. Open **My Orders** and confirm that the new order appears and that the cart is now empty.
7. Return to **My Wallet** and show the order amount deducted (for example, `-53.00`).

**Message:** An order covered in full is recorded as paid immediately, without opening a Stripe session, and the cart is only cleared after the confirmation succeeds. The selected governorate is saved with the order and automatically feeds the governorate analytics.

---

## 5. Scene Four — Admin Analytics and Expenses (2:30–3:45)

1. Sign out, then sign in with the admin account.
2. Open the **Dashboard**; show the sales summary and quick indicators, then move from the **sidebar** to **Reports & Finance**.
3. Open **Sales Analytics**:
   - Show the **year filter** bar, select **2026** and then **All Years**; note that every indicator is recalculated.
   - Explain the six cards: total sales, platform commission at 10%, vendor payouts, expenses, discounts, and **net profit**.
   - Use the quick navigation bar to jump to **Best Sellers**, then **Profit Formula**, then **Governorates**.
   - Show each product's contribution percentage to the line item value, the ranking of governorates by highest and lowest purchases (Cairo/Giza), and the counter for unrecognized addresses.
4. Open **Operating Expenses** from the sidebar:
   - Show the total of **$2.00**, the average, and the largest category.
   - Show the full ledger (hosting $1.20 + marketing $0.80) and the category breakdown.
   - Mention that deleting an expense recalculates net profit immediately, but **do not add or delete an expense during the demo** to avoid changing the numbers.
5. Return to the **Dashboard** and mention that it presents the same figures in a condensed form along with the latest orders.

**Message:** Analytics and expenses are now two separate pages in the sidebar, and the dashboard ties sales to commission and expenses and answers "What sells? Where? And how much do we actually earn?"

---

## 6. Scene Five — Order Cancellation and Balance Refund (3:45–5:00)

1. From the admin panel, open **Orders**.
2. Find the new order number.
3. Change its status to **Cancelled** from the inline list, or open the details and click **Cancel Order**.
4. Confirm the action.
5. Show that the order status is now **Cancelled** and that the commission has been reversed.
6. Sign out and sign in as the customer.
7. Open **My Wallet**: the balance should return to **$500.00**, with a refund transaction for the order amount.
8. Open **My Orders**: the new order appears as cancelled, and order #22 is still cancelled.

**Message:** Cancellation is not just a change of color; it returns the full value (cash and balance) to the wallet, ready to be used for any future purchase, and it reverses the platform commission only once.

---

## 7. Scene Six — Vendor Fulfillment and Closing (5:00–6:30)

1. Sign out and sign in with the vendor account.
2. Open the **Vendor Panel**, then **Orders**, and note that the vendor panel uses the same dark admin-style design (sidebar, cards, and tables) with a menu specific to the vendor.
3. Open order **#8** (Anker PowerCore — status Shipped).
4. Show that shipping is managed per **OrderDetail** rather than per order as a whole, and that the overall order status advances only when all line items are complete.
5. Explain that the vendor sees their earnings after commission in the wallet, and that withdrawal requests are managed by the admin.
6. (Optional) Do not click "Delivered" unless you want to show the final transition; it will change the order status in the database.
7. Close with the final slide: "TechXpress does not just sell products; it is a complete cycle of trust between the customer, the vendor, and the platform."
8. Open the floor for questions.

---

## 8. Fallback Plan (If Something Breaks)

| Problem | Action |
|---|---|
| Unable to sign in | Use another tab that is already signed in, restart the application, or switch to the recorded video. |
| Customer balance is not $500 | Open orders and cancel any pending demo order; if the problem persists, use the video. |
| Slow network | Do not use Stripe; follow the wallet balance path only. |
| Error in the admin panel | Reload the page once, then continue from Orders. |
| Running out of time | Limit the demo to: sign in → balance → admin dashboard → order cancellation → closing. |

---

## 9. After the Demo

- Cancel any new demo order from the admin panel so that the customer's balance returns to $500.
- Do not delete the demo expenses ($1.20 + $0.80), because they explain net profit.
- Stop the application:
```powershell
Get-Process TechXpress.Web -ErrorAction SilentlyContinue | Stop-Process -Force
```
- Attach the video and `TechXpress-Presentation.pdf` to the submission links.

---

## 10. Quick Verification Points

- The **year filter** changes sales, commission, expenses, and analytics all together.
- **Governorates** are stored explicitly with every new order, and are extracted from the shipping address as a fallback for older orders; unrecognized addresses are shown separately.
- **Net profit** = commission − expenses − discounts absorbed by the platform.
- **Commission** is only counted for confirmed orders, and is reversed on cancellation or return.
- The **balance** can be topped up at any time ($1–$1,000) and used for any future purchase; an order covered in full never opens Stripe.
