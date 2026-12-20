using System;

namespace VsaPortfolio
{
    // =========================================================================
    // II HISSE (VARIANT A): SEHER TECILI YARDIM VE PRIORITET IDAREETME SISTEMI
    // Muqayise: Standart Sirali Massiv  vs  Max-Heap + Hes Cedveli
    // =========================================================================

    public class EmergencyCase
    {
        public string FinCode;
        public string Name;
        public int Urgency;          // 1..10 (10 en tecili)
        public long ArrivalOrder;    // Eyni tecililikde evvel gelen birinci qebul olsun deye

        public EmergencyCase(string finCode, string name, int urgency, long arrivalOrder)
        {
            FinCode = finCode;
            Name = name;
            Urgency = urgency;
            ArrivalOrder = arrivalOrder;
        }

        // Prioritet muqayisesi: once tecililik, beraberdirse qeydiyyat sirasi (FIFO)
        public bool IsMoreUrgentThan(EmergencyCase other)
        {
            if (Urgency != other.Urgency) return Urgency > other.Urgency;
            return ArrivalOrder < other.ArrivalOrder;
        }
    }

    // -------------------------------------------------------------------------
    // YANASMA 1: STANDART SIRALI MASSIV (Sorted Array)
    // Qeydiyyat: O(N) surusdurme | Qebul: O(1) | FIN axtaris: O(N) xetti
    // -------------------------------------------------------------------------
    public class SortedArrayEmergency
    {
        private EmergencyCase[] _queue = new EmergencyCase[64];
        private int _qCount = 0;

        private EmergencyCase[] _history = new EmergencyCase[64];
        private int _hCount = 0;

        public int WaitingCount => _qCount;

        public void Register(EmergencyCase p)
        {
            if (p == null) return;
            if (_qCount == _queue.Length) _queue = Grow(_queue, _qCount);
            if (_hCount == _history.Length) _history = Grow(_history, _hCount);

            // Ikili axtarisla yeri tapiriq, en tecili element massivin sonunda qalir
            int low = 0, high = _qCount;
            while (low < high)
            {
                int mid = low + (high - low) / 2;
                if (p.IsMoreUrgentThan(_queue[mid])) low = mid + 1;
                else high = mid;
            }

            // Elementleri saga surusdururuk -> O(N)
            for (int i = _qCount; i > low; i--) _queue[i] = _queue[i - 1];
            _queue[low] = p;
            _qCount++;

            _history[_hCount++] = p;
        }

        public EmergencyCase AdmitNext()
        {
            if (_qCount == 0) return null;
            EmergencyCase top = _queue[--_qCount];
            _queue[_qCount] = null;
            return top;
        }

        public EmergencyCase PeekNext() => _qCount == 0 ? null : _queue[_qCount - 1];

        // FIN-kod ile butun tarixceni xetti axtarisla tapir -> O(N)
        public EmergencyCase[] FindByFin(string fin)
        {
            if (string.IsNullOrEmpty(fin)) return new EmergencyCase[0];
            int count = 0;
            for (int i = 0; i < _hCount; i++)
                if (_history[i].FinCode == fin) count++;

            EmergencyCase[] res = new EmergencyCase[count];
            int idx = 0;
            for (int i = 0; i < _hCount; i++)
                if (_history[i].FinCode == fin) res[idx++] = _history[i];
            return res;
        }

        private static EmergencyCase[] Grow(EmergencyCase[] arr, int count)
        {
            EmergencyCase[] next = new EmergencyCase[arr.Length * 2];
            for (int i = 0; i < count; i++) next[i] = arr[i];
            return next;
        }
    }

    // -------------------------------------------------------------------------
    // YANASMA 2A: SIFIRDAN MAX-HEAP (Prioritet Novbesi)
    // Push: O(log N) | PopMax: O(log N) | Peek: O(1)
    // -------------------------------------------------------------------------
    public class PatientMaxHeap
    {
        private EmergencyCase[] _heap = new EmergencyCase[64];
        private int _count = 0;

        public int Count => _count;

        public void Push(EmergencyCase p)
        {
            if (_count == _heap.Length)
            {
                EmergencyCase[] next = new EmergencyCase[_heap.Length * 2];
                for (int i = 0; i < _count; i++) next[i] = _heap[i];
                _heap = next;
            }
            _heap[_count] = p;
            SiftUp(_count);
            _count++;
        }

        public EmergencyCase PopMax()
        {
            if (_count == 0) return null;
            EmergencyCase max = _heap[0];
            _count--;
            if (_count > 0)
            {
                _heap[0] = _heap[_count];
                _heap[_count] = null;
                SiftDown(0);
            }
            else _heap[0] = null;
            return max;
        }

        public EmergencyCase PeekMax() => _count == 0 ? null : _heap[0];

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (_heap[i].IsMoreUrgentThan(_heap[parent]))
                {
                    Swap(i, parent);
                    i = parent;
                }
                else break;
            }
        }

        private void SiftDown(int i)
        {
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int best = i;

                if (left < _count && _heap[left].IsMoreUrgentThan(_heap[best])) best = left;
                if (right < _count && _heap[right].IsMoreUrgentThan(_heap[best])) best = right;

                if (best != i) { Swap(i, best); i = best; }
                else break;
            }
        }

        private void Swap(int a, int b)
        {
            EmergencyCase t = _heap[a]; _heap[a] = _heap[b]; _heap[b] = t;
        }
    }

    // -------------------------------------------------------------------------
    // YANASMA 2B: SIFIRDAN HES CEDVELI (Separate Chaining + Polinom/MAD)
    // Orta axtaris ve elave etme: O(1)
    // -------------------------------------------------------------------------
    public class PatientFinHashTable
    {
        private class HistoryNode
        {
            public EmergencyCase Data;
            public HistoryNode Next;
            public HistoryNode(EmergencyCase data) { Data = data; }
        }

        private class Bucket
        {
            public string Fin;
            public HistoryNode Head, Tail;
            public int Count;
            public Bucket Next;

            public Bucket(string fin, EmergencyCase first, Bucket next)
            {
                Fin = fin;
                Head = Tail = new HistoryNode(first);
                Count = 1;
                Next = next;
            }

            public void Add(EmergencyCase item)
            {
                Tail.Next = new HistoryNode(item);
                Tail = Tail.Next;
                Count++;
            }
        }

        private Bucket[] _buckets;
        private int _uniqueCount;
        private const long P = 109345121L;
        private const long A = 374123L;
        private const long B = 82917L;

        public PatientFinHashTable(int capacity = 67)
        {
            _buckets = new Bucket[NextPrime(capacity)];
        }

        private int Hash(string key)
        {
            ulong h = 0;
            for (int i = 0; i < key.Length; i++) h = h * 37UL + key[i];
            long modP = (long)(h % (ulong)P);
            return (int)(((A * modP + B) % P) % _buckets.Length);
        }

        public void AddRecord(EmergencyCase p)
        {
            if (p == null || string.IsNullOrEmpty(p.FinCode)) return;
            int idx = Hash(p.FinCode);

            Bucket cur = _buckets[idx];
            while (cur != null)
            {
                if (cur.Fin == p.FinCode) { cur.Add(p); return; }
                cur = cur.Next;
            }

            _buckets[idx] = new Bucket(p.FinCode, p, _buckets[idx]);
            _uniqueCount++;

            if (_uniqueCount >= _buckets.Length) Rehash(NextPrime(_buckets.Length * 2));
        }

        public EmergencyCase[] FindByFin(string fin)
        {
            if (string.IsNullOrEmpty(fin)) return new EmergencyCase[0];
            Bucket cur = _buckets[Hash(fin)];
            while (cur != null)
            {
                if (cur.Fin == fin)
                {
                    EmergencyCase[] res = new EmergencyCase[cur.Count];
                    HistoryNode h = cur.Head;
                    int i = 0;
                    while (h != null) { res[i++] = h.Data; h = h.Next; }
                    return res;
                }
                cur = cur.Next;
            }
            return new EmergencyCase[0];
        }

        private void Rehash(int newCap)
        {
            Bucket[] old = _buckets;
            _buckets = new Bucket[newCap];
            for (int i = 0; i < old.Length; i++)
            {
                Bucket b = old[i];
                while (b != null)
                {
                    Bucket next = b.Next;
                    int idx = Hash(b.Fin);
                    b.Next = _buckets[idx];
                    _buckets[idx] = b;
                    b = next;
                }
            }
        }

        private static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n <= 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;
            for (int i = 5; i * i <= n; i += 6)
                if (n % i == 0 || n % (i + 2) == 0) return false;
            return true;
        }

        private static int NextPrime(int n)
        {
            if (n <= 2) return 2;
            if (n % 2 == 0) n++;
            while (!IsPrime(n)) n += 2;
            return n;
        }
    }

    // -------------------------------------------------------------------------
    // YANASMA 2: MAX-HEAP + HES CEDVELI BIRLIKDE
    // -------------------------------------------------------------------------
    public class HeapHashEmergency
    {
        private readonly PatientMaxHeap _heap = new PatientMaxHeap();
        private readonly PatientFinHashTable _hash = new PatientFinHashTable();

        public int WaitingCount => _heap.Count;

        public void Register(EmergencyCase p)
        {
            if (p == null) return;
            _heap.Push(p);
            _hash.AddRecord(p);
        }

        public EmergencyCase AdmitNext() => _heap.PopMax();
        public EmergencyCase PeekNext() => _heap.PeekMax();
        public EmergencyCase[] FindByFin(string fin) => _hash.FindByFin(fin);
    }
}
