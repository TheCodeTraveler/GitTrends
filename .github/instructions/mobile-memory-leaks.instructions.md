---
description: 'Memory leaks in .NET MAUI on iOS and Mac Catalyst: circular references and event subscriptions'
applyTo: '**/*.ios.cs,**/*.maccatalyst.cs,**/*.macios.cs,**/Platforms/iOS/**,**/Platforms/MacCatalyst/**,**/*Handler*.cs'
---

# Memory leaks on iOS and Mac Catalyst

## Break reference cycles that include a native object

Look for pairs of objects that keep each other alive, where at least one is a native object (an `NSObject`, which includes every view). Subscribing to an event makes such a link: whoever raises the event now holds on to whoever listens.

* A listener that uses no fields or properties can be a `static` method.
* A listener that needs state goes in a small plain class, not derived from `NSObject`, that reaches back through a `WeakReference`.
* In a handler, subscribe in `ConnectHandler` and unsubscribe in `DisconnectHandler`.

Why: a cycle like this may never be collected, so both objects stay in memory.

This view never goes away, because its own text field holds it through the event:

```csharp
public sealed class SearchBox : UIView
{
	readonly UITextField field = new();

	public SearchBox()
	{
		AddSubview(field);
		field.EditingChanged += HandleEditingChanged;
	}

	void HandleEditingChanged(object? sender, EventArgs e) => SetNeedsLayout();
}
```

In a handler, give the event to a separate object that knows the virtual view only weakly and doesn't know the handler at all:

```csharp
public interface ISearchField : IView
{
	void UpdateQuery(string query);
}

public partial class SearchFieldHandler() : ViewHandler<ISearchField, UITextField>(ViewMapper)
{
	readonly TextListener listener = new();

	protected override UITextField CreatePlatformView() => new();

	protected override void ConnectHandler(UITextField platformView)
	{
		base.ConnectHandler(platformView);
		listener.Start(VirtualView, platformView);
	}

	protected override void DisconnectHandler(UITextField platformView)
	{
		listener.Stop(platformView);
		base.DisconnectHandler(platformView);
	}

	sealed class TextListener
	{
		WeakReference<ISearchField>? weakSearchField;

		public void Start(ISearchField searchField, UITextField platformView)
		{
			weakSearchField = new(searchField);
			platformView.EditingChanged += HandleEditingChanged;
		}

		public void Stop(UITextField platformView)
		{
			platformView.EditingChanged -= HandleEditingChanged;
			weakSearchField = null;
		}

		void HandleEditingChanged(object? sender, EventArgs e)
		{
			if (sender is UITextField field
				&& weakSearchField is not null
				&& weakSearchField.TryGetTarget(out var searchField))
			{
				searchField.UpdateQuery(field.Text ?? string.Empty);
			}
		}
	}
}
```

More: [Memory Leaks in the .NET MAUI wiki](https://github.com/dotnet/maui/wiki/Memory-Leaks).
