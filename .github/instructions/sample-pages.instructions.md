---
description: 'Sample pages: every new or changed page starts with a header that says what it shows and how to use it'
applyTo: 'samples/**'
---

# Sample Pages

For repos with a sample app.

## Start every page with a header

Every new or changed sample page starts with a `Label` that says in one to three short sentences what the page shows and how to use it. A page that only lists other pages describes the list.

```xaml
<VerticalStackLayout>
    <Label Text="This page shows how to copy text. Type something, then tap Copy." />
    <Entry Placeholder="Text to copy" />
    <Button Text="Copy" />
</VerticalStackLayout>
```
