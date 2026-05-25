using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CSharpVersionHistoryTest : MonoBehaviour
{
    void Start()
    {
        Debug.Log("===== C# VERSION HISTORY TEST (1.0 → 10.0) =====");

        TestCSharp10();
        TestCSharp9();
        TestCSharp8();
        TestCSharp7();
        TestCSharp6();
        TestCSharp5();
        TestCSharp4();
        TestCSharp3();
        TestCSharp2();
        TestCSharp1();
    }

   
    // C# 10.0 (2021)
    void TestCSharp10()
    {
        Debug.Log("---- C# 10.0 ----");

        // File-scoped namespace (syntax feature - shown as comment)
        // namespace Game;

        // Global using (concept only)
        Debug.Log("Feature: Global using + file scoped namespace (syntax improvements)");

        // Record struct (conceptual example)
        var player = new PlayerData("Dev", 100);
        Debug.Log($"Record Struct style data: {player}");
    }

    public readonly struct PlayerData
    {
        public string Name { get; }
        public int Health { get; }

        public PlayerData(string name, int health)
        {
            Name = name;
            Health = health;
        }

        public override string ToString()
        {
            return $"Name={Name}, Health={Health}";
        }
    }

    // C# 9.0 (2020)
   
    void TestCSharp9()
    {
        Debug.Log("---- C# 9.0 ----");

        // Top-level statements (concept)
        Debug.Log("Feature: Top-level programs (no Main needed in console apps)");

        // Init-only properties (concept simulation)
        var p = new Player { Name = "UnityPlayer" };
        Debug.Log($"Init-only style object: {p.Name}");
    }

    public class Player
    {
        public string Name { get; set; }
    }

   
    // C# 8.0 (2019)
    void TestCSharp8()
    {
        Debug.Log("---- C# 8.0 ----");

        // Nullable reference concept
        string? maybeName = null;
        Debug.Log($"Nullable reference: {(maybeName == null ? "NULL" : maybeName)}");

        // Range (Unity supports in newer versions)
        int[] arr = { 10, 20, 30, 40, 50 };
        int[] slice = arr[1..4];
        Debug.Log("Range slice: " + string.Join(",", slice));
    }

    // C# 7.x (2017–2018)
    void TestCSharp7()
    {
        Debug.Log("---- C# 7.x ----");

        // Tuples
        (string name, int age) person = ("Dev", 22);
        Debug.Log($"Tuple: {person.name}, {person.age}");

        // Pattern matching
        object obj = "Unity C#";
        if (obj is string s)
        {
            Debug.Log("Pattern match: " + s);
        }

        // Local function
        int Add(int a, int b) => a + b;
        Debug.Log("Local function: " + Add(5, 10));
    }

    // C# 6.0 (2015)
    void TestCSharp6()
    {
        Debug.Log("---- C# 6.0 ----");

        string name = "Unity";

        // String interpolation
        Debug.Log($"Hello {name}");

        // Null-conditional (safe access)
        string maybe = null;
        Debug.Log("Null safe length: " + (maybe?.Length ?? 0));
    }

    // C# 5.0 (2012)
    async void TestCSharp5()
    {
        Debug.Log("---- C# 5.0 ----");

        Debug.Log("Async started...");
        await System.Threading.Tasks.Task.Delay(500);
        Debug.Log("Async/await completed");
    }

    // C# 4.0 (2010)
    void TestCSharp4()
    {
        Debug.Log("---- C# 4.0 ----");

        dynamic value = "Hello Dynamic";
        Debug.Log("Dynamic type: " + value);

        PrintInfo(name: "Unity", age: 5);
    }

    void PrintInfo(string name, int age = 0)
    {
        Debug.Log($"Named + Optional params: {name}, {age}");
    }

    // C# 3.0 (2007)
    void TestCSharp3()
    {
        Debug.Log("---- C# 3.0 ----");

        // Lambda
        Func<int, int> square = x => x * x;
        Debug.Log("Lambda: " + square(6));

        // var
        var message = "Implicit typing";
        Debug.Log(message);

        // LINQ
        int[] nums = { 1, 2, 3, 4, 5 };
        var result = nums.Where(n => n > 3);
        Debug.Log("LINQ result: " + string.Join(",", result));
    }

    // C# 2.0 (2005)
    void TestCSharp2()
    {
        Debug.Log("---- C# 2.0 ----");

        // Generics
        List<int> list = new List<int> { 10, 20, 30 };
        Debug.Log("Generics count: " + list.Count);

        // Nullable
        int? age = null;
        Debug.Log("Nullable int: " + (age.HasValue ? age.ToString() : "null"));

        // Iterator (yield simulation not fully shown in Unity MonoBehaviour)
        Debug.Log("Iterator/yield introduced in C# 2.0");
    }

    // C# 1.0 (2002)
    void TestCSharp1()
    {
        Debug.Log("---- C# 1.0 ----");

        try
        {
            int x = 10;
            int y = 0;

            int result = x / y;
            Debug.Log(result);
        }
        catch (Exception ex)
        {
            Debug.Log("Exception Handling (try-catch): " + ex.Message);
        }

        Debug.Log("Basic OOP: classes, objects, inheritance introduced in C# 1.0");
    }
}