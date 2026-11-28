# Inventory example

A standalone in-memory inventory, C# 5 compatible. Three item kinds (indices 0–2), maximum 99 of each. Add/remove quantities must be positive and valid; failure leaves state unchanged. Count rejects invalid indices. Save uses exactly three comma-separated canonical decimal integers. Load accepts only canonical strings in range and is atomic on failure. No external I/O, no packages, no network. Each instance has independent state.
