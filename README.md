# MovieRental Exercise

This project is a dummy representation of a movie rental system.  
It originally contained several issues and missing features that were addressed and improved as part of the exercise.

Below are the problems, explanations, and implemented solutions.

---

## 📌 Issue 1 — Application crashed on startup

### **Cause of the problem**

The `RentalFeatures` service was incorrectly registered as **Singleton**, while it depended on `MovieRentalDbContext`, which is **Scoped**.

This created a **service lifetime mismatch**:

- `DbContext` is created once per request
- A Singleton service lives for the entire application lifetime
- The Singleton captured a Scoped DbContext instance
- That instance became stale or disposed across requests

This resulted in runtime errors, such as:

> `InvalidOperationException: Cannot consume scoped service 'MovieRentalDbContext' from singleton 'RentalFeatures'.`

### **Fix**

Registered the service correctly:

```csharp
builder.Services.AddScoped<IRentalFeatures, RentalFeatures>();
```

Now both services share the same lifetime:

- Fresh DbContext per request  
- Fresh RentalFeatures per request  
- No stale references or invalid object usage  

A service can only depend on services of equal or longer lifetimes.

---

## 📌 Issue 2 — Save method was synchronous instead of async

### **Before (Synchronous)**

```csharp
public Rental Save(Rental rental)
{
    _movieRentalDb.SaveChanges();  // Thread BLOCKS here
    return rental;
}
```

The thread is blocked doing nothing while waiting for the database I/O operation.

---

### **After (Asynchronous)**

```csharp
public async Task<Rental> SaveAsync(Rental rental)
{
    await _movieRentalDb.SaveChangesAsync();  // Thread is RELEASED here
    return rental;
}
```

With async:

- The thread is released back to the pool  
- The request scales better under load  
- The application remains responsive  

---

## 📌 Feature: Filter rentals by customer name + new endpoint

The rental filtering method was completed.  
The endpoint was added to retrieve rentals associated with a customer.

---

## 📌 Feature: Create Customer entity + update Rental to use FK

A new **Customer** entity was created and the Rental model updated:

- Replaced `CustomerName` string with `CustomerId` (int)
- Introduced a foreign key relationship

### ✔ Benefits

- Database enforces valid customer IDs
- Customer data is centralized and normalized
- Renaming a customer updates in one place
- Faster indexed joins instead of string comparisons

Filtering logic was updated to reference the related `Customer` entity.

---

## 📌 Review of MovieFeatures — Get all movies method

Issues with the method:

### ❌ Loads all movies at once
If the database has 100k movies, all are loaded into memory → poor performance.

### ❌ No pagination
API consumers cannot request smaller subsets.

### ❌ No filtering
Users expect search by title, category, year, etc.

### ❌ No ordering
Results come back unsorted and unpredictable.

### ❌ Returns concrete `List<T>`
Better to return `IEnumerable<T>` or `IQueryable<T>` to avoid unnecessary materialization.

---

## 📌 Global exception handling

No exceptions were being caught in the API.

There are two approaches:

### ✔ Built-in ASP.NET Core handler

Configured in `Program.cs`:

```csharp
app.UseExceptionHandler(errorApp =>
{
    // Custom error pipeline
});
```

### ✔ Custom global exception middleware (recommended)

Allows:

- Centralized error logging
- Custom error responses
- Handling different exception types
- Cleaner controllers

Either solution prevents internal errors from leaking to the client.

---

# 🌟 Challenge: Automatic Payment Processing

A new feature was implemented to support multiple payment providers.

### ✅ What was added

- Endpoint to save pending rentals and generate a payment redirect URL
- Webhook endpoint to finalize or cancel rental depending on payment result
- Payload handling logic for mapping the provider response
- `PaymentProviderFactory` to dynamically resolve providers by string key

### 🎯 Extensibility

More payment providers can be added without modifying existing code—just register new provider classes and update the factory.

### ❗ Payment failure logic

If payment fails:

- Rental is NOT created
- System prevents storing invalid or unpaid rentals

This ensures system integrity.

---

# ✔ Final Notes

The project now includes:

- Proper DI lifetimes
- Asynchronous database operations
- Normalized relational model with Customers
- Improved querying
- Centralized exception handling
- Multi-provider payment processing
- Expandable architecture
