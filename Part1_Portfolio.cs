using System;

namespace VsaPortfolio
{
    // =========================================================================
    // I HISSE: PRAKTIK KODLASDIRMA PORTFOLIOSU (SEMESTR LAB 1-4 + 4 MOVZU)
    // Qeyd: Hazir List, Dictionary, Stack, Queue ve ya Array.Sort istifade olunmayib.
    // =========================================================================

    // -------------------------------------------------------------------------
    // 1. XETTI STRUKTURLAR (Lab 1, Lab 2, Lab 3)
    // -------------------------------------------------------------------------

    // Lab 1: Singly Linked List (AddFirst, AddLast, InsertAfter, Delete, Search, Min/Max, Reverse)
    public class IntNode
    {
        public int Value;
        public IntNode Next;
        public IntNode(int value) { Value = value; }
    }

    public class SinglyLinkedList
    {
        private IntNode _head;
        public int Count { get; private set; }

        public void AddFirst(int val) // O(1)
        {
            IntNode node = new IntNode(val);
            node.Next = _head;
            _head = node;
            Count++;
        }

        public void AddLast(int val) // O(n)
        {
            IntNode node = new IntNode(val);
            if (_head == null) { _head = node; Count++; return; }
            IntNode cur = _head;
            while (cur.Next != null) cur = cur.Next;
            cur.Next = node;
            Count++;
        }

        public bool InsertAfter(int target, int newVal) // O(n)
        {
            IntNode cur = _head;
            while (cur != null && cur.Value != target) cur = cur.Next;
            if (cur == null) return false;
            IntNode node = new IntNode(newVal);
            node.Next = cur.Next;
            cur.Next = node;
            Count++;
            return true;
        }

        public bool Search(int val) // O(n)
        {
            IntNode cur = _head;
            while (cur != null) { if (cur.Value == val) return true; cur = cur.Next; }
            return false;
        }

        public bool Delete(int val) // O(n)
        {
            if (_head == null) return false;
            if (_head.Value == val) { _head = _head.Next; Count--; return true; }
            IntNode cur = _head;
            while (cur.Next != null && cur.Next.Value != val) cur = cur.Next;
            if (cur.Next == null) return false;
            cur.Next = cur.Next.Next;
            Count--;
            return true;
        }

        public int GetMin() // O(n)
        {
            if (_head == null) throw new InvalidOperationException("Siyahi bosdur");
            int min = _head.Value;
            for (IntNode c = _head.Next; c != null; c = c.Next) if (c.Value < min) min = c.Value;
            return min;
        }

        public int GetMax() // O(n)
        {
            if (_head == null) throw new InvalidOperationException("Siyahi bosdur");
            int max = _head.Value;
            for (IntNode c = _head.Next; c != null; c = c.Next) if (c.Value > max) max = c.Value;
            return max;
        }

        public void Reverse() // O(n) vaxt, O(1) yaddas
        {
            IntNode prev = null, cur = _head;
            while (cur != null)
            {
                IntNode next = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = next;
            }
            _head = prev;
        }
    }

    // Lab 2: Stack (Browser Undo History - LIFO, Push/Pop O(1))
    public class UndoStack
    {
        private class Node
        {
            public string Action;
            public Node Next;
            public Node(string action, Node next) { Action = action; Next = next; }
        }

        private Node _top;
        public int Count { get; private set; }

        public void Push(string action) { _top = new Node(action, _top); Count++; }

        public string Pop()
        {
            if (_top == null) return null;
            string res = _top.Action;
            _top = _top.Next;
            Count--;
            return res;
        }
    }

    // Lab 2 & Lab 3: Queue (Print / Aptek & Avtobus Novbesi - FIFO, Enqueue/Dequeue O(1))
    public class PrintQueue
    {
        private class Node
        {
            public string Person;
            public Node Next;
            public Node(string person) { Person = person; }
        }

        private Node _front, _rear;
        public int Count { get; private set; }

        public void Enqueue(string person)
        {
            Node node = new Node(person);
            if (_rear == null) _front = _rear = node;
            else { _rear.Next = node; _rear = node; }
            Count++;
        }

        public string Dequeue()
        {
            if (_front == null) return null;
            string res = _front.Person;
            _front = _front.Next;
            if (_front == null) _rear = null;
            Count--;
            return res;
        }
    }

    // -------------------------------------------------------------------------
    // 2. REKURSIV / CESIDLEME ALQORITMLERI (Merge Sort & Quick Sort)
    // -------------------------------------------------------------------------
    public static class SimpleSorts
    {
        // Sabit (stable) Merge Sort - butun hallarda O(n log n)
        public static void MergeSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1) return;
            int[] temp = new int[arr.Length];
            MergeSortRec(arr, temp, 0, arr.Length - 1);
        }

        private static void MergeSortRec(int[] arr, int[] temp, int left, int right)
        {
            if (left >= right) return;
            int mid = left + (right - left) / 2;
            MergeSortRec(arr, temp, left, mid);
            MergeSortRec(arr, temp, mid + 1, right);

            int i = left, j = mid + 1, k = left;
            while (i <= mid && j <= right)
                temp[k++] = arr[i] <= arr[j] ? arr[i++] : arr[j++];
            while (i <= mid) temp[k++] = arr[i++];
            while (j <= right) temp[k++] = arr[j++];
            for (int x = left; x <= right; x++) arr[x] = temp[x];
        }

        // Quick Sort (orta elementi pivot secerek) - orta O(n log n)
        public static void QuickSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1) return;
            QuickSortRec(arr, 0, arr.Length - 1);
        }

        private static void QuickSortRec(int[] arr, int low, int high)
        {
            if (low >= high) return;
            int mid = low + (high - low) / 2;
            Swap(arr, mid, high);

            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot) { i++; Swap(arr, i, j); }
            }
            Swap(arr, i + 1, high);
            int p = i + 1;

            QuickSortRec(arr, low, p - 1);
            QuickSortRec(arr, p + 1, high);
        }

        private static void Swap(int[] arr, int a, int b) { int t = arr[a]; arr[a] = arr[b]; arr[b] = t; }
    }

    // -------------------------------------------------------------------------
    // 3. AXTARIS / HES STRUKTURLARI (Lab 4: Separate Chaining + Open Addressing)
    // -------------------------------------------------------------------------

    // Lab 4 - Tapsiriq 1: Separate Chaining + Polinom Hes (a=37) + MAD + Dinamik Resize/Shrink
    public class SeparateChainingHash
    {
        private class Entry
        {
            public string Key, Value;
            public Entry Next;
            public Entry(string k, string v, Entry next) { Key = k; Value = v; Next = next; }
        }

        private Entry[] _buckets;
        public int Count { get; private set; }
        public double LoadFactor => (double)Count / _buckets.Length;

        private const long P = 109345121L, A = 374123L, B = 82917L;

        public SeparateChainingHash(int size = 11) { _buckets = new Entry[NextPrime(size)]; }

        private int GetIndex(string key)
        {
            ulong h = 0;
            for (int i = 0; i < key.Length; i++) h = h * 37UL + key[i];
            long modP = (long)(h % (ulong)P);
            return (int)(((A * modP + B) % P) % _buckets.Length);
        }

        public void Put(string key, string value)
        {
            int idx = GetIndex(key);
            for (Entry c = _buckets[idx]; c != null; c = c.Next)
                if (c.Key == key) { c.Value = value; return; }

            _buckets[idx] = new Entry(key, value, _buckets[idx]);
            Count++;
            if (LoadFactor >= 1.0) Rehash(NextPrime(_buckets.Length * 2));
        }

        public string Get(string key)
        {
            for (Entry c = _buckets[GetIndex(key)]; c != null; c = c.Next)
                if (c.Key == key) return c.Value;
            return null;
        }

        public bool Remove(string key)
        {
            int idx = GetIndex(key);
            Entry cur = _buckets[idx], prev = null;
            while (cur != null)
            {
                if (cur.Key == key)
                {
                    if (prev == null) _buckets[idx] = cur.Next;
                    else prev.Next = cur.Next;
                    Count--;
                    if (_buckets.Length > 11 && LoadFactor < 0.25) Rehash(NextPrime(_buckets.Length / 2));
                    return true;
                }
                prev = cur; cur = cur.Next;
            }
            return false;
        }

        private void Rehash(int newCap)
        {
            Entry[] old = _buckets;
            _buckets = new Entry[newCap];
            for (int i = 0; i < old.Length; i++)
            {
                Entry c = old[i];
                while (c != null)
                {
                    Entry next = c.Next;
                    int idx = GetIndex(c.Key);
                    c.Next = _buckets[idx];
                    _buckets[idx] = c;
                    c = next;
                }
            }
        }

        private static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n <= 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;
            for (int i = 5; i * i <= n; i += 6) if (n % i == 0 || n % (i + 2) == 0) return false;
            return true;
        }

        private static int NextPrime(int n) { if (n <= 2) return 2; if (n % 2 == 0) n++; while (!IsPrime(n)) n += 2; return n; }
    }

    // Lab 4 - Tapsiriq 2: Open Addressing (Quadratic Probing + Lazy Deletion - Firewall IP Blacklist)
    public class OpenAddressingHash
    {
        private enum State { Empty, Active, Deleted }
        private struct Slot { public string Key; public State State; }

        private Slot[] _table;
        private int _active, _occupied;
        public int Count => _active;

        public OpenAddressingHash(int size = 17) { _table = new Slot[NextPrime(size)]; }

        private int Hash(string key)
        {
            ulong h = 0;
            for (int i = 0; i < key.Length; i++) h = h * 37UL + key[i];
            return (int)(h % (ulong)_table.Length);
        }

        public bool Insert(string ip)
        {
            if ((double)(_occupied + 1) / _table.Length > 0.5) Rehash(NextPrime(_table.Length * 2));
            int pos = Hash(ip), firstDel = -1, step = 0;
            while (_table[pos].State != State.Empty)
            {
                if (_table[pos].State == State.Active && _table[pos].Key == ip) return false;
                if (_table[pos].State == State.Deleted && firstDel == -1) firstDel = pos;
                step++;
                pos = (pos + 2 * step - 1) % _table.Length; // Kvadratik addim: H_i = (H_{i-1} + 2i - 1) mod N
            }
            int target = firstDel != -1 ? firstDel : pos;
            if (_table[target].State == State.Empty) _occupied++;
            _table[target].Key = ip;
            _table[target].State = State.Active;
            _active++;
            return true;
        }

        public bool Contains(string ip)
        {
            int pos = Hash(ip), step = 0;
            while (_table[pos].State != State.Empty)
            {
                if (_table[pos].State == State.Active && _table[pos].Key == ip) return true;
                step++;
                pos = (pos + 2 * step - 1) % _table.Length;
                if (step >= _table.Length) break;
            }
            return false;
        }

        public bool Remove(string ip) // Lazy Deletion: DELETED isaresi zenciri qirmir
        {
            int pos = Hash(ip), step = 0;
            while (_table[pos].State != State.Empty)
            {
                if (_table[pos].State == State.Active && _table[pos].Key == ip)
                {
                    _table[pos].State = State.Deleted;
                    _active--;
                    return true;
                }
                step++;
                pos = (pos + 2 * step - 1) % _table.Length;
                if (step >= _table.Length) break;
            }
            return false;
        }

        private void Rehash(int newCap)
        {
            Slot[] old = _table;
            _table = new Slot[newCap];
            _active = _occupied = 0;
            for (int i = 0; i < old.Length; i++)
                if (old[i].State == State.Active) Insert(old[i].Key);
        }

        private static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n <= 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;
            for (int i = 5; i * i <= n; i += 6) if (n % i == 0 || n % (i + 2) == 0) return false;
            return true;
        }

        private static int NextPrime(int n) { if (n <= 2) return 2; if (n % 2 == 0) n++; while (!IsPrime(n)) n += 2; return n; }
    }

    // -------------------------------------------------------------------------
    // 4. QEYRI-XETTI STRUKTUR (Binary Search Tree - BST)
    // -------------------------------------------------------------------------
    public class SimpleBST
    {
        private class Node
        {
            public int Key;
            public string Value;
            public Node Left, Right;
            public Node(int key, string value) { Key = key; Value = value; }
        }

        private Node _root;
        public int Count { get; private set; }

        public void Insert(int key, string value) => _root = InsertRec(_root, key, value);

        private Node InsertRec(Node node, int key, string value)
        {
            if (node == null) { Count++; return new Node(key, value); }
            if (key < node.Key) node.Left = InsertRec(node.Left, key, value);
            else if (key > node.Key) node.Right = InsertRec(node.Right, key, value);
            else node.Value = value;
            return node;
        }

        public string Search(int key)
        {
            Node cur = _root;
            while (cur != null)
            {
                if (key == cur.Key) return cur.Value;
                cur = key < cur.Key ? cur.Left : cur.Right;
            }
            return null;
        }

        public bool Delete(int key)
        {
            int oldCount = Count;
            _root = DeleteRec(_root, key);
            return Count < oldCount;
        }

        private Node DeleteRec(Node node, int key)
        {
            if (node == null) return null;
            if (key < node.Key) node.Left = DeleteRec(node.Left, key);
            else if (key > node.Key) node.Right = DeleteRec(node.Right, key);
            else
            {
                if (node.Left == null) { Count--; return node.Right; }
                if (node.Right == null) { Count--; return node.Left; }

                Node minRight = node.Right;
                while (minRight.Left != null) minRight = minRight.Left;
                node.Key = minRight.Key;
                node.Value = minRight.Value;
                node.Right = DeleteRec(node.Right, minRight.Key);
            }
            return node;
        }

        public int[] InOrderKeys()
        {
            int[] res = new int[Count];
            int idx = 0;
            FillInOrder(_root, res, ref idx);
            return res;
        }

        private void FillInOrder(Node node, int[] res, ref int idx)
        {
            if (node == null) return;
            FillInOrder(node.Left, res, ref idx);
            res[idx++] = node.Key;
            FillInOrder(node.Right, res, ref idx);
        }
    }
}
