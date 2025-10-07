using Spectre.Console;

namespace csb_labfree_automation.utils;

public static class CourseLogger
{
    
    
public static void LogCourse(string message) => AnsiConsole.MarkupLine($"[blue]{message}[/]");
public static void LogSubCourse(string message) => AnsiConsole.MarkupLine($"[yellow]├─────{message}[/]");
public static void LogCourseItem(string message) => AnsiConsole.MarkupLine($"[lime]├─────────{message}[/]");
public static void LogCourseItemQuiz(string message) => AnsiConsole.MarkupLine($"[green]├─────────────{message}[/]");
public static void LogResult(string message, bool success=true) =>
    AnsiConsole.MarkupLine($"{(success ? "[bold green]" : "[bold red]")}{message} [/]");

public static void LogError(string message) => AnsiConsole.MarkupLine($"[bold red][/]: {message}");
public static void LogWarn(string message) => AnsiConsole.MarkupLine($"[bold yellow][/]: {message}");
public static void LogInfo(string message)
    => AnsiConsole.MarkupLine($"[aqua][INFO][/]: {message}");
}