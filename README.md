# GameLog

A lightweight fluent logging utility for Unity.

## Installation

- Install `com.grignardreagent.gamelog` through Unity Package Manager.
- Or add with url "https://github.com/Julianne-Natalie-Stingray/GameLog.git".

## Use

Example use:
```csharp
GameLog.Warning(this)
    .Subsystem("Movement")
    .Name(LogName.ClassAndGameObject)
    .Issue(LogIssue.Invalid("speed"))
    .Action(LogAction.ClampValue)
    .Write();
```

### Declare Log Type
First, declare what you want to log:
```csharp
GameLog.Error(this); // Log an error in the console
GameLog.Warning(this); // Log a warning in the console
GameLog.Info(this); // Log a message in the console
```
Dependency Injection is used to customize log message.
These methods return a LogBuilder, an intermediate class in the fluent process.

`context` is optional. Passing a Unity object lets Unity associate the console entry with that object; omit it for static/non-Unity systems.
```csharp
GameLog.Error();
GameLog.Warning();
GameLog.Info();
```
This is because GameLog only resolves UnityEngine.Object.

### Declare Subsystem and Source Name (optional but recommended)
GameLog tags each log message with optional "Subsystem" and "Source" names.
For example, a typical log with:
```csharp
GameLog.Warning(this)
    .Subsystem("SubsystemName")
    .Name(LogName.Class)
    // ...
    .Write();
```
will be shown as:
```text
[Subsystem: SourceClass] ...
```
Subsystem name must be specified with a string. 
LogName is not available if the source is a pure csharp class.
Supported source names:
```csharp
LogName.Class;
LogName.GameObject;
LogName.ClassAndGameObject;
```

### Declare Issue (optional):
These issues are supported:
```csharp
public static LogIssue NotAssigned(string name)
    => new($"\"{name}\" is not assigned in the Inspector. ");

public static LogIssue IsNull(string name)
    => new($"\"{name}\" is null. ");

public static LogIssue CannotFind(string requested, string source)
    => new($"\"Cannot find {requested} in {source}. \"");

public static LogIssue CannotFind(string requested)
    => new($"\"Cannot find {requested}. \"");

public static LogIssue MissingComponent<T>()
    => new($"\"{typeof(T).Name}\" component is missing. ");

public static LogIssue Invalid(string name)
    => new($"\"{name}\" is invalid. ");

public static LogIssue Specify(string text)
    => new(text);
```

### Declare Action (optional):
These issues are supported:
```csharp
public static LogAction DisableComponent =>
    new("Component disabled. ");

public static LogAction DisableGameObject =>
    new("GameObject disabled. ");

public static LogAction RemoveInvalid =>
    new("Invalid value removed. ");

public static LogAction ClampValue =>
    new("Value clamped. ");

public static LogAction Return =>
    new("Operation will return. ");

public static LogAction UseFallback =>
    new("Fallback will be used. ");

public static LogAction UseFallbackValue(string valueString) =>
    new($"Fallback value \"{valueString}\" will be used. ");

public static LogAction Ignore =>
    new("Issue will be ignored. ");

/// <summary>
/// The program will be stuck at that spot. 
/// </summary>
public static LogAction Abort =>
    new("Operation will be aborted. ");

public static LogAction Specify(string text)
    => new(text);
```


## Requirements

- Unity 2022.2 or newer.
