using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab3_2_Var12
{
    
    public class Account : IComparable<Account>
    {
        public string OwnerCode { get; set; }
        public double Balance { get; set; }

        public Account(string ownerCode, double balance)
        {
            OwnerCode = ownerCode;
            Balance = balance;
        }

        public void Deposit(double amount) => Balance += amount;

        public void Withdraw(double amount)
        {
            if (amount <= Balance)
                Balance -= amount;
            else
                Console.WriteLine($" Недостатньо коштів на рахунку {OwnerCode}!");
        }

        public void Transfer(Account target, double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                target.Balance += amount;
                Console.WriteLine($" Переказано {amount:F2} з {OwnerCode} на {target.OwnerCode}");
            }
            else
                Console.WriteLine($" Недостатньо коштів для переказу з {OwnerCode}!");
        }

        public void Convert(double rate) => Balance *= rate;

        public override string ToString() => $"Код: {OwnerCode}, Сума: {Balance:F2} грн";

       
        public int CompareTo(Account? other)
        {
            if (other is null) return 1;
            return Balance.CompareTo(other.Balance);
        }
    }

    
    public class Node<T>
    {
        public T Data;
        public Node<T>? Left;
        public Node<T>? Right;

        public Node(T data) => Data = data;
    }

    
    public class BinaryTree<T> where T : IComparable<T>
    {
        public Node<T>? Root;

        public void Insert(T data) => Root = InsertRec(Root, data);

        private Node<T> InsertRec(Node<T>? root, T data)
        {
            if (root is null) return new Node<T>(data);

            if (data.CompareTo(root.Data) < 0)
                root.Left = InsertRec(root.Left, data);
            else
                root.Right = InsertRec(root.Right, data);

            return root;
        }

        
        public void InOrder(Node<T>? node)
        {
            if (node is null) return;

            InOrder(node.Left);
            Console.WriteLine(node.Data);
            InOrder(node.Right);
        }
    }

    
    internal class Program
    {
        static void Main()
        {
            
            Console.InputEncoding = System.Text.Encoding.Unicode;
            Console.OutputEncoding = System.Text.Encoding.Unicode;

            Console.WriteLine(" Лабораторна робота 3.2\n");

            
            Account[] accountsArray =
            {
                new("A01", 1000),
                new("A02", 1500),
                new("A03", 800)
            };

            Console.WriteLine("Масив рахунків:");
            foreach (var acc in accountsArray)
                Console.WriteLine(acc);

            
            List<Account> accountList = new(accountsArray);
            accountList.Add(new Account("A04", 2000));
            accountList[0].Deposit(500);
            accountList.RemoveAt(2);

            Console.WriteLine("\nСписок рахунків (List<T>):");
            foreach (var acc in accountList)
                Console.WriteLine(acc);

            
            ArrayList arrayList = new();
            arrayList.AddRange(accountList);
            arrayList.Add(new Account("A05", 3000));

            Console.WriteLine("\nArrayList:");
            foreach (Account acc in arrayList)
                Console.WriteLine(acc);

            
            BinaryTree<Account> tree = new();
            foreach (var acc in accountList)
                tree.Insert(acc);

            Console.WriteLine("\nБінарне дерево (центрований обхід):");
            tree.InOrder(tree.Root);

            Console.WriteLine("\n Програма завершена.");
        }
    }
}
