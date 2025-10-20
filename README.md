# Unity Singleton Utilities

This package provides two generic singleton base classes for Unity projects:

-   `Singleton<T>`: A simple MonoBehaviour-based singleton.
-   `PersistentSingleton<T>`: A singleton that persists across scene loads.

## Features

-   Easy-to-use generic singleton pattern for Unity MonoBehaviours
-   Ensures only one instance exists at runtime
-   Optionally persists the singleton across scenes
-   Minimal boilerplate for your own singleton classes

## Usage

### Singleton<T>

Inherit from `Singleton<T>` to create a non-persistent singleton:

```csharp
using ran.utilities;

public class GameManager : Singleton<GameManager>
{
    protected override void Awake()
    {
        base.Awake();
        // Your initialization code here
    }
}
```

### PersistentSingleton<T>

Inherit from `PersistentSingleton<T>` to create a singleton that survives scene changes:

```csharp
using ran.utilities;

public class AudioManager : PersistentSingleton<AudioManager>
{
    protected override void Awake()
    {
        base.Awake();
        // Your initialization code here
    }
}
```

## API Reference

### Singleton<T>

-   `Instance`: Access the singleton instance
-   `IsInstanceExists`: Check if the instance exists
-   `Awake()`: Handles singleton instantiation and duplicate destruction

### PersistentSingleton<T>

-   Inherits all features from `Singleton<T>`
-   Overrides `Awake()` to call `DontDestroyOnLoad`

## Installation

### Option 1: Unity Git Package Manager (Recommended)

Add the following line to your project's `manifest.json` dependencies:

```json
"com.ran-utils.singleton": "https://github.com/khalishzhafran/utils-singleton.git"
```

This will automatically fetch and update the package via Unity's Package Manager.

### Option 2: Manual Copy

Copy the `Runtime/Singleton` folder into your Unity project's `Assets` directory.

## License

Copyright (c) 2025 Ran. Free to use, modify, and distribute for personal and commercial projects as long as this notice remains intact.
