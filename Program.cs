using System;
using System.Collections.Generic;

class Node
{
    public int Value;
    public Node? Left;
    public Node? Right;
    public Node(int value) { Value = value; }
}

class Program
{
    static Node? root = null;
    static int compareCount = 0;
    static int nodeCount = 0;

    static Node Insert(Node? node, int key)
    {
        if (node == null)
        {
            nodeCount++;
            return new Node(key);
        }
        if (key < node.Value)
            node.Left = Insert(node.Left, key);
        else if (key > node.Value)
            node.Right = Insert(node.Right, key);
        return node;
    }

    static bool Search(Node? node, int key)
    {
        if (node == null)
            return false;
        compareCount++;
        if (key == node.Value)
            return true;
        if (key < node.Value)
            return Search(node.Left, key);
        return Search(node.Right, key);
    }

    static void Inorder(Node? node, List<int> output)
    {
        if (node == null)
            return;
        Inorder(node.Left, output);
        output.Add(node.Value);
        Inorder(node.Right, output);
    }

    static int Depth(Node? node)
    {
        if (node == null)
            return 0;
        return 1 + Math.Max(Depth(node.Left), Depth(node.Right));
    }

    static void Main()
    {
        int[] values = { 42, 18, 65, 9, 27, 55, 90, 33 };
        foreach (int v in values)
            root = Insert(root, v);

        Console.WriteLine("Вузлів після восьми вставок: " + nodeCount);

        List<int> sorted = new List<int>();
        Inorder(root, sorted);
        Console.WriteLine("Симетричний обхід: " + string.Join(" ", sorted));

        compareCount = 0;
        bool found55 = Search(root, 55);
        Console.WriteLine("search(root, 55): " + (found55 ? "так" : "ні") + ", порівнянь: " + compareCount);

        compareCount = 0;
        bool found30 = Search(root, 30);
        Console.WriteLine("search(root, 30): " + (found30 ? "так" : "ні") + ", порівнянь: " + compareCount);

        Console.WriteLine("Глибина найдовшої гілки: " + Depth(root));

        root = Insert(root, 27);
        Console.WriteLine("Вузлів після повторної вставки 27: " + nodeCount);

        Node? degenerate = null;
        int[] ascending = { 9, 18, 27, 33, 42, 55, 65, 90 };
        foreach (int v in ascending)
            degenerate = Insert(degenerate, v);
        compareCount = 0;
        Search(degenerate, 90);
        Console.WriteLine("Вироджене дерево, пошук 90: порівнянь " + compareCount);
    }
}