using UnityEngine;

public static class GameLog
{
    public static LogBuilder Error(Object context = null)
        => new(LogType.Error, context);

    public static LogBuilder Warning(Object context = null)
        => new(LogType.Warning, context);

    public static LogBuilder Info(Object context = null)
        => new(LogType.Log, context);

    public struct LogBuilder
    {
        private readonly LogType _type;
        private readonly Object _context;

        private string _subsystem;
        private LogName _name;
        private LogIssue? _issue;
        private LogAction? _action;

        public LogBuilder(LogType type, Object context)
        {
            _type = type;
            _context = context;

            _subsystem = null;
            _name = LogName.Class;
            _issue = null;
            _action = null;
        }

        public LogBuilder Subsystem(string subsystem)
        {
            _subsystem = subsystem;
            return this;
        }

        public LogBuilder Name(LogName name)
        {
            _name = name;
            return this;
        }

        public LogBuilder Issue(LogIssue issue)
        {
            _issue = issue;
            return this;
        }

        public LogBuilder Action(LogAction action)
        {
            _action = action;
            return this;
        }

        [HideInCallstack]
        public readonly void Write()
        {
            string message = LogFormatter.Format(
                _context,
                _subsystem,
                _name,
                _issue,
                _action);

            switch (_type)
            {
                case LogType.Error:
                    if (_context)
                        Debug.LogError(message, _context);
                    else
                        Debug.LogError(message);
                    break;

                case LogType.Warning:
                    if (_context)
                        Debug.LogWarning(message, _context);
                    else
                        Debug.LogWarning(message);
                    break;

                case LogType.Assert:
                case LogType.Log:
                case LogType.Exception:
                default:
                    if (_context)
                        Debug.Log(message, _context);
                    else
                        Debug.Log(message);
                    break;
            }
        }
    }

    private static class LogFormatter
    {
        public static string Format(
            Object context,
            string _subsystem,
            LogName _name,
            LogIssue? _issue,
            LogAction? _action)
        {
            string subsystem = _subsystem ?? "";

            string name = "";
            if (context)
            {
                name = _name switch
                {
                    LogName.Class => context.GetType().Name,
                    LogName.GameObject => context switch
                    {
                        Component component => component.gameObject.name,
                        GameObject gameObject => gameObject.name,
                        _ => context.name
                    },
                    LogName.ClassAndGameObject => context switch
                    {
                        Component component =>
                            component.gameObject.name + "/" + context.GetType().Name,
                        GameObject gameObject =>
                            gameObject.name + "/" + context.GetType().Name,
                        _ => context.name + "/" + context.GetType().Name
                    },
                    _ => ""
                };
            }

            string source;
            if (string.IsNullOrWhiteSpace(subsystem)
                && string.IsNullOrWhiteSpace(name))
            {
                source = "";
            }
            else
            {
                string connector =
                    !string.IsNullOrWhiteSpace(subsystem)
                    && !string.IsNullOrWhiteSpace(name)
                        ? ": "
                        : "";

                source = $"[{subsystem}{connector}{name}] ";
            }

            string issue;
            if (_issue is LogIssue logIssue
                && !string.IsNullOrWhiteSpace(logIssue.Message))
                issue = logIssue.Message;
            else issue = "";

            string action;
            if (_action is LogAction logAction
                && !string.IsNullOrWhiteSpace(logAction.Message))
                action = logAction.Message;
            else action = "";

            return source + issue + action;
        }
    }

}

    public enum LogName
    {
        Class,
        GameObject,
        ClassAndGameObject,
        None
    }

    public readonly struct LogIssue
    {
        public string Message { get; }

        private LogIssue(string message)
            => Message = message;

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
    }

    public readonly struct LogAction
    {
        public string Message { get; }

        private LogAction(string message)
            => Message = message;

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
    }