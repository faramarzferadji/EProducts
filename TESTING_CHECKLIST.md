# 🧪 Complete Testing Checklist

## Pre-Implementation Testing (Current State)

### ❌ Before Adding Cart Clear Code:

- [ ] Add items to cart
- [ ] Complete checkout
- [ ] Place order successfully
- [ ] **Problem:** Items still in cart after order ❌
- [ ] Cart badge still shows count ❌
- [ ] Cart page still shows items ❌

---

## Post-Implementation Testing (After Adding Code)

### ✅ After Adding Cart Clear Code:

#### Test 1: Single Item Order
- [ ] Login to application
- [ ] Add 1 product to cart
- [ ] Cart badge shows "1"
- [ ] Go to cart page, verify 1 item
- [ ] Click "Checkout"
- [ ] Fill in delivery information
- [ ] Select "United States" as country
- [ ] Verify label shows "Zip Code"
- [ ] Select "Cash on Delivery"
- [ ] Click "Place Order"
- [ ] ✅ **Order created successfully message appears**
- [ ] ✅ **Cart badge shows 0 or disappears**
- [ ] ✅ **Navigate to cart - should be empty**
- [ ] ✅ **Order appears in Orders page**

#### Test 2: Multiple Items Order
- [ ] Login to application
- [ ] Add Product A to cart (quantity 2)
- [ ] Add Product B to cart (quantity 1)
- [ ] Add Product C to cart (quantity 3)
- [ ] Cart badge shows "6" (total items)
- [ ] Go to cart page, verify 3 products
- [ ] Click "Checkout"
- [ ] Fill in delivery information
- [ ] Select "Canada" as country
- [ ] Verify label shows "Postal Code"
- [ ] Verify state label shows "Province"
- [ ] Select "Cash on Delivery"
- [ ] Click "Place Order"
- [ ] ✅ **Order created with all 3 products**
- [ ] ✅ **Cart badge shows 0**
- [ ] ✅ **Cart is completely empty**

#### Test 3: Canada Address
- [ ] Add items to cart
- [ ] Go to checkout
- [ ] Select "Canada" from country dropdown
- [ ] ✅ **Label changes to "Postal Code"**
- [ ] ✅ **Label changes to "Province"**
- [ ] ✅ **Placeholder shows "A1A 1A1"**
- [ ] Enter valid Canadian postal code (e.g., M5H 2N2)
- [ ] Enter province (e.g., ON)
- [ ] Complete order
- [ ] ✅ **Order created successfully**
- [ ] ✅ **Cart cleared**

#### Test 4: US Address  
- [ ] Add items to cart
- [ ] Go to checkout
- [ ] Select "United States" from country dropdown
- [ ] ✅ **Label shows "Zip Code"**
- [ ] ✅ **Label shows "State"**
- [ ] ✅ **Placeholder shows "10001"**
- [ ] Enter valid US zip code (e.g., 10001)
- [ ] Enter state (e.g., NY)
- [ ] Complete order
- [ ] ✅ **Order created successfully**
- [ ] ✅ **Cart cleared**

#### Test 5: Payment Completion (COD)
- [ ] Place an order with COD
- [ ] Go to Orders page
- [ ] Click on the order
- [ ] Verify "Payment Status: Pending"
- [ ] Verify "Order Status: Pending"
- [ ] Click "Mark as Paid (COD)" button
- [ ] ✅ **Payment status changes to "Completed"**
- [ ] ✅ **Order status changes to "Processing"**
- [ ] ✅ **Payment date is set**
- [ ] ✅ **Success message appears**

#### Test 6: Order Cancellation
- [ ] Place an order
- [ ] Go to order details
- [ ] Click "Cancel Order" button
- [ ] Confirm cancellation in dialog
- [ ] ✅ **Order status changes to "Cancelled"**
- [ ] ✅ **Cancel button disappears**
- [ ] ✅ **Success message appears**

#### Test 7: Credit Card Option (Placeholder)
- [ ] Go to checkout
- [ ] Select "Credit Card" payment method
- [ ] Complete order
- [ ] On order details page
- [ ] Click "Pay with Card" button
- [ ] ✅ **Alert shows "Stripe payment integration coming soon!"**

#### Test 8: Multiple Users
- [ ] Login as User 1
- [ ] Add items to cart
- [ ] Place order
- [ ] ✅ **User 1 cart cleared**
- [ ] Logout
- [ ] Login as User 2
- [ ] Add items to cart
- [ ] Place order
- [ ] ✅ **User 2 cart cleared**
- [ ] ✅ **User 1 cart still empty (verify in database if possible)**

#### Test 9: Cart Badge Update
- [ ] Add 5 items to cart
- [ ] Cart badge shows "5"
- [ ] Complete checkout
- [ ] ✅ **Cart badge immediately shows 0 after redirect**
- [ ] Refresh the page
- [ ] ✅ **Cart badge still shows 0**
- [ ] Navigate away and back
- [ ] ✅ **Cart badge remains 0**

#### Test 10: Empty Cart After Order
- [ ] Place an order successfully
- [ ] Click on "Cart" link in navigation
- [ ] ✅ **"Your cart is empty" message displayed**
- [ ] ✅ **No items shown**
- [ ] ✅ **"Continue Shopping" or similar button available**

---

## Edge Cases Testing

#### Edge Case 1: Network Interruption
- [ ] Add items to cart
- [ ] Start checkout process
- [ ] **Simulate:** Stop ShoppingCart.API mid-checkout
- [ ] Complete order form
- [ ] Click "Place Order"
- [ ] ✅ **Order should still be created (if Order.API is running)**
- [ ] ✅ **Error logged about cart clearing**
- [ ] ✅ **User sees success message (order created)**
- [ ] Restart ShoppingCart.API
- [ ] Manually clear cart or place another order

#### Edge Case 2: Concurrent Requests
- [ ] Open application in 2 browser tabs
- [ ] Login as same user in both
- [ ] Add different items in each tab
- [ ] Complete checkout in Tab 1
- [ ] ✅ **Order created**
- [ ] Switch to Tab 2
- [ ] Refresh cart in Tab 2
- [ ] ✅ **Cart should be empty in Tab 2 as well**

#### Edge Case 3: Already Empty Cart
- [ ] Ensure cart is empty
- [ ] Manually trigger cart clear endpoint (if possible)
- [ ] ✅ **No error occurs**
- [ ] ✅ **"Cart is already empty" message in response**

#### Edge Case 4: Invalid User ID
- [ ] Attempt to clear cart with invalid/non-existent user ID
- [ ] ✅ **Returns success (cart already empty scenario)**
- [ ] ✅ **No database errors**

---

## Performance Testing

#### Performance Test 1: Large Cart
- [ ] Add 20+ items to cart
- [ ] Complete checkout
- [ ] ✅ **Order created in < 2 seconds**
- [ ] ✅ **Cart cleared in < 500ms**
- [ ] ✅ **No timeout errors**

#### Performance Test 2: Response Time
- [ ] Use browser dev tools (F12 → Network tab)
- [ ] Complete a normal checkout
- [ ] Check API call timings:
  - [ ] Order creation: < 1000ms
  - [ ] Cart clear: < 300ms
  - [ ] Total checkout time: < 2000ms

---

## Database Verification

### Check Cart Tables:

**Before Order:**
```sql
-- Should show cart items
SELECT * FROM CartHeaders WHERE UserId = 'YOUR_USER_ID';
SELECT * FROM CartDetails WHERE CartHeaderId = [ID_FROM_ABOVE];
```

**After Order:**
```sql
-- Should return no rows
SELECT * FROM CartHeaders WHERE UserId = 'YOUR_USER_ID';
SELECT * FROM CartDetails WHERE CartHeaderId = [ID_FROM_ABOVE];
```

### Check Order Tables:

**After Order:**
```sql
-- Should show the new order
SELECT * FROM OrderHeaders WHERE UserId = 'YOUR_USER_ID' ORDER BY OrderDate DESC;

-- Should show order items
SELECT * FROM OrderDetails WHERE OrderHeaderId = [ORDER_ID];
```

---

## API Endpoint Testing

### Test Cart Clear Endpoint Directly:

**Using PowerShell:**
```powershell
$userId = "YOUR_USER_ID_HERE"
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/Clear/$userId" -Method Delete
```

**Expected Response:**
```json
{
  "isSuccess": true,
  "result": null,
  "message": "Cart cleared successfully"
}
```

**Using cURL:**
```bash
curl -X DELETE http://localhost:5160/api/Cart/Clear/YOUR_USER_ID_HERE
```

### Test Order Status Update:

**Using PowerShell:**
```powershell
$orderId = 1
$body = '"Processing"'
Invoke-RestMethod -Uri "http://localhost:5175/api/Orders/$orderId/Status" `
  -Method Put `
  -Body $body `
  -ContentType "application/json"
```

### Test Payment Status Update:

**Using PowerShell:**
```powershell
$orderId = 1
$body = '"Completed"'
Invoke-RestMethod -Uri "http://localhost:5175/api/Orders/$orderId/PaymentStatus" `
  -Method Put `
  -Body $body `
  -ContentType "application/json"
```

---

## Logging Verification

### Check Visual Studio Output Window

**Should see logs like:**

```
[Information] Order created: 123 for user abc-123-def
[Information] Attempting to clear cart for user: abc-123-def
[Information] Removed 3 items from cart for user abc-123-def
[Information] Cart cleared successfully for user: abc-123-def
[Information] Cart cleared for user abc-123-def after order #123
```

**If cart clear fails:**
```
[Warning] Failed to clear cart for user abc-123-def: Connection timeout
```

---

## Regression Testing

### Ensure Previous Features Still Work:

- [ ] Product browsing
- [ ] Product search
- [ ] Add to cart
- [ ] Update cart quantity
- [ ] Remove single item from cart
- [ ] View product details
- [ ] User registration
- [ ] User login/logout
- [ ] View order history
- [ ] View order details

---

## Browser Compatibility Testing

Test in multiple browsers:

- [ ] Chrome
- [ ] Firefox
- [ ] Edge
- [ ] Safari (if available)

**For each browser:**
- [ ] Complete checkout process
- [ ] Verify cart clears
- [ ] Check cart badge updates
- [ ] Verify no JavaScript errors in console

---

## Mobile Responsive Testing

- [ ] Test checkout on mobile viewport
- [ ] Country dropdown accessible
- [ ] Form fields usable
- [ ] Cart badge visible
- [ ] Order placement works
- [ ] Cart clears after order

---

## Security Testing

- [ ] Cannot clear another user's cart
- [ ] Session timeout redirects to login
- [ ] Order requires authentication
- [ ] No SQL injection in cart clear
- [ ] CSRF token validated on checkout

---

## Final Acceptance Criteria

### ✅ All Must Pass:

1. [ ] User can add items to cart
2. [ ] User can complete checkout
3. [ ] Order is created in database
4. [ ] Cart is automatically cleared after order
5. [ ] Cart badge shows 0 after order
6. [ ] Cart page shows empty state
7. [ ] Order appears in Orders page with correct data
8. [ ] Payment can be marked as completed
9. [ ] Order can be cancelled
10. [ ] Country selection works (US/Canada)
11. [ ] Postal code labeling adapts to country
12. [ ] No errors in console logs
13. [ ] No database errors
14. [ ] Application performs well (< 2s checkout)
15. [ ] Multiple users don't interfere with each other

---

## Bug Report Template

If you find issues, document them:

**Bug Title:**  
[Brief description]

**Steps to Reproduce:**
1. 
2. 
3. 

**Expected Result:**  
[What should happen]

**Actual Result:**  
[What actually happens]

**Screenshots:**  
[If applicable]

**Browser:**  
[Chrome/Firefox/etc.]

**Error Messages:**  
[From console or Visual Studio]

**Severity:**  
- [ ] Critical (blocking)
- [ ] High (major functionality)
- [ ] Medium (workaround exists)
- [ ] Low (cosmetic)

---

## Success! 🎉

When all checkboxes above are ✅, your implementation is complete and tested!

**Congratulations on building a complete e-commerce checkout flow with:**
- Multi-country support
- Dynamic form labels
- Payment processing
- Automatic cart management
- Order tracking
- Status updates

---

**Happy Testing! 🚀**
