<p align="center">
  <img src="docs/images/Hornbill.png" alt="Hornbill Logo" width="100%" />
</p>

<h1 align="center">🐦 Hornbill</h1>

<p align="center">
  <strong>Fast. Smart. Always up to date.</strong>
</p>

<p align="center">
  An intelligent client-side data engine that keeps your applications fast and always in sync with your APIs.
</p>

---

## 🚀 What is Hornbill?

**Hornbill** is a lightweight, developer-friendly data layer that goes beyond traditional caching.

It doesn’t just store data—it **understands where your data comes from**, keeps it updated automatically, and delivers it instantly when your app needs it.

---

## ⚡ Why Hornbill?

Most caching solutions are passive.

**Hornbill is active.**

- 🔄 Knows your API sources  
- ⚡ Serves data instantly from cache  
- 🧠 Refreshes in the background  
- 🌐 Works great for offline-first apps  

---

## 🧠 Key Features

- 🔄 **Automatic API Sync**  
  Link cache entries directly to APIs and keep them updated

- ⚡ **Instant Cache Access**  
  Near-zero latency responses from local storage

- 🕒 **Stale-While-Revalidate**  
  Return cached data immediately while refreshing in the background

- 📦 **Object Persistence**  
  Store complex objects without re-creation

- 🧩 **Clean Developer API**  
  Minimal, expressive, and easy to use

---

## 🧬 Example Usage

```csharp
var users = await hornbill.GetAsync("users", policy => policy
    .FromApi("/api/users")
    .RefreshEvery(TimeSpan.FromMinutes(10))
    .UseStaleWhileRevalidate());