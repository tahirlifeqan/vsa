using System;

namespace VsaPortfolio
{
    // =========================================================================
    // I HISSE: PRAKTIK KODLASDIRMA PORTFOLIOSU (4 MOVZU)
    // Qeyd: Hazir List, Dictionary, Stack, Queue ve ya Array.Sort istifade olunmayib.
    // =========================================================================

    // -------------------------------------------------------------------------
    // 1. XETTI STRUKTURLAR (Lab 1-3: Linked List, Stack, Queue)
    // -------------------------------------------------------------------------
    public class SongNode
    {
        public int Id;
        public string Name;
        public string Artist;
        public SongNode Next;

        public SongNode(int id, string name, string artist)
        {
            Id = id;
            Name = name;
            Artist = artist;
        }
    }

    public class PlaylistLinkedList
    {
        private SongNode _head;
        public int Count { get; private set; }

        // Sona elave etme - O(n)
        public void AddLast(int id, string name, string artist)
        {
            SongNode node = new SongNode(id, name, artist);
            if (_head == null) { _head = node; Count++; return; }

            SongNode cur = _head;
            while (cur.Next != null) cur = cur.Next;
            cur.Next = node;
            Count++;
        }

        // ID ile axtaris - O(n)
        public SongNode Search(int id)
        {
            SongNode cur = _head;
            while (cur != null)
            {
                if (cur.Id == id) return cur;
                cur = cur.Next;
            }
            return null;
        }

        // ID ile silme - O(n)
        public bool Delete(int id)
        {
            if (_head == null) return false;
            if (_head.Id == id) { _head = _head.Next; Count--; return true; }

            SongNode cur = _head;
            while (cur.Next != null && cur.Next.Id != id) cur = cur.Next;
            if (cur.Next == null) return false;

            cur.Next = cur.Next.Next;
            Count--;
            return true;
        }

        // Siyahini yerinde tersine cevirme (Lab 1) - O(n) vaxt, O(1) yaddas
        public void Reverse()
        {
            SongNode prev = null;
            SongNode cur = _head;
            while (cur != null)
            {
                SongNode next = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = next;
            }
            _head = prev;
        }
    }

    public class UndoStack // LIFO - Push/Pop O(1)
    {
        private class Node
        {
            public string Action;
            public Node Next;
            public Node(string action, Node next) { Action = action; Next = next; }
        }

        private Node _top;
        public int Count { get; private set; }

        public void Push(string action)
        {
            _top = new Node(action, _top);
            Count++;
        }

        public string Pop()
        {
            if (_top == null) return null;
            string res = _top.Action;
            _top = _top.Next;
            Count--;
            return res;
        }
    }

    public class PrintQueue // FIFO - Enqueue/Dequeue O(1)
    {
        private class Node
        {
            public string Student;
            public Node Next;
            public Node(string student) { Student = student; }
        }

        private Node _front;
        private Node _rear;
        public int Count { get; private set; }

        public void Enqueue(string student)
        {
            Node node = new Node(student);
            if (_rear == null) _front = _rear = node;
            else { _rear.Next = node; _rear = node; }
            Count++;
        }

        public string Dequeue()
        {
            if (_front == null) return null;
            string res = _front.Student;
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
                if (arr[j] <= pivot)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }
            Swap(arr, i + 1, high);
            int p = i + 1;

            QuickSortRec(arr, low, p - 1);
            QuickSortRec(arr, p + 1, high);
        }

        private static void Swap(int[] arr, int a, int b)
        {
            int t = arr[a]; arr[a] = arr[b]; arr[b] = t;
        }
    }

    // -------------------------------------------------------------------------
    // 3. AXTARIS / HES STRUKTURU (Lab 4: Separate Chaining + MAD)
    // -------------------------------------------------------------------------
    public class SimpleHashTable
    {
        private class Entry
        {
            public string Key;
            public string Value;
            public Entry Next;
            public Entry(string k, string v, Entry next) { Key = k; Value = v; Next = next; }
        }

        private Entry[] _buckets;
        public int Count { get; private set; }

        private const long P = 109345121L;
        private const long A = 374123L;
        private const long B = 82917L;

        public SimpleHashTable(int size = 17)
        {
            _buckets = new Entry[size];
        }

        // Polinom hes (a=37) + MAD sixisdirma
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
            Entry cur = _buckets[idx];
            while (cur != null)
            {
                if (cur.Key == key) { cur.Value = value; return; }
                cur = cur.Next;
            }
            _buckets[idx] = new Entry(key, value, _buckets[idx]);
            Count++;
        }

        public string Get(string key)
        {
            int idx = GetIndex(key);
            Entry cur = _buckets[idx];
            while (cur != null)
            {
                if (cur.Key == key) return cur.Value;
                cur = cur.Next;
            }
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
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }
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

                // 2 usaqli hal: sag terefin en kiciyi ile evez edirik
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
