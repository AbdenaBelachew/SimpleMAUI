# Section 4 / Section 7 — Legacy Xamarin.Forms Review

## Bugs
1. `DiscountPercent` is used as a fractional value even though `ApplyDiscount(10)` naturally means 10 percent. The original calculation subtracts `total * 10`, producing an invalid negative result. The MAUI version converts percentage units by dividing by 100.
2. There is no validation for negative or greater-than-100 values.
3. The class implements `INotifyPropertyChanged` but does not actually raise `PropertyChanged` when `DiscountPercent` or the collection changes, so bindings can become stale.
4. Repeated calls should explicitly replace the current discount, not create accidental compounding. The port sets a validated current percentage.

The MAUI port uses `ObservableObject`, `[ObservableProperty]`, `ObservableCollection`, and a relay command.
