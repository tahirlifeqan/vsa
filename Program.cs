using System;
using System.Diagnostics;

namespace VsaPortfolio
{
    // Tek giris noqtesi: I Hisse demo + 8 Unit/Edge Case testi + II Hisse Benchmark
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Qarabag Universiteti | KOM25 | Feqan Tahirli");
            Console.WriteLine("VSA Portfolio ve Mini-Case (Variant A)\n");

            RunTests();
            RunBenchmark();
        }

        static void Assert(bool ok, string msg)
        {
            if (!ok) throw new Exception("TEST XETASI: " + msg);
        }

        // 3-cu Bolme: Unit & Edge Case Testleri (8 ssenari)
        static void RunTests()
        {
            Console.WriteLine("=== UNIT VE EDGE CASE TESTLERI ===");

            // 1. Bos struktur
            var sa1 = new SortedArrayEmergency();
            var hh1 = new HeapHashEmergency();
            Assert(sa1.AdmitNext() == null && hh1.AdmitNext() == null, "Bos novbe null vermelidir");
            Assert(sa1.FindByFin("AZE1").Length == 0 && hh1.FindByFin("AZE1").Length == 0, "Bos axtaris bos olmalidir");
            Console.WriteLine("  [PASS] 1. Bos struktur testi");

            // 2. Tek element
            var one = new EmergencyCase("AZE777", "Tek Xeste", 7, 1);
            sa1.Register(one); hh1.Register(one);
            Assert(sa1.AdmitNext().FinCode == "AZE777" && hh1.AdmitNext().FinCode == "AZE777", "Tek element xetasi");
            Assert(hh1.FindByFin("AZE777").Length == 1, "Qebuldan sonra tarixce qalmalidir");
            Console.WriteLine("  [PASS] 2. Tek element testi");

            // 3. Tekrarlanan acarlar (eyni tecililikde FIFO + eyni FIN)
            var sa3 = new SortedArrayEmergency();
            var hh3 = new HeapHashEmergency();
            for (int i = 1; i <= 4; i++)
            {
                var c = new EmergencyCase(i % 2 == 1 ? "FIN01" : "FIN02", "X" + i, 5, i);
                sa3.Register(c); hh3.Register(c);
            }
            for (long seq = 1; seq <= 4; seq++)
                Assert(sa3.AdmitNext().ArrivalOrder == seq && hh3.AdmitNext().ArrivalOrder == seq, "FIFO pozuldu");
            Assert(hh3.FindByFin("FIN01").Length == 2, "Eyni FIN ucun 2 qeyd olmalidir");
            Console.WriteLine("  [PASS] 3. Tekrarlanan acarlar ve FIFO testi");

            // 4. Menfi ve sifir deyerler
            var sa4 = new SortedArrayEmergency();
            var hh4 = new HeapHashEmergency();
            int[] vals = { 0, -5, 10, -1, 0, 3 };
            for (int i = 0; i < vals.Length; i++)
            {
                var c = new EmergencyCase("F" + i, "P" + i, vals[i], i + 1);
                sa4.Register(c); hh4.Register(c);
            }
            int[] exp = { 10, 3, 0, 0, -1, -5 };
            for (int i = 0; i < exp.Length; i++)
                Assert(sa4.AdmitNext().Urgency == exp[i] && hh4.AdmitNext().Urgency == exp[i], "Menfi/sifir xetasi");
            Console.WriteLine("  [PASS] 4. Menfi ve sifir deyerler testi");

            // 5. Artiq siralanmis giris (1..10)
            var sa5 = new SortedArrayEmergency();
            var hh5 = new HeapHashEmergency();
            for (int u = 1; u <= 10; u++) { var c = new EmergencyCase("A" + u, "P", u, u); sa5.Register(c); hh5.Register(c); }
            for (int u = 10; u >= 1; u--) Assert(sa5.AdmitNext().Urgency == u && hh5.AdmitNext().Urgency == u, "Artan giris xetasi");
            Console.WriteLine("  [PASS] 5. Artiq siralanmis (artan) giris testi");

            // 6. Ters siralanmis giris (10..1)
            var sa6 = new SortedArrayEmergency();
            var hh6 = new HeapHashEmergency();
            for (int u = 10; u >= 1; u--) { var c = new EmergencyCase("D" + u, "P", u, 11 - u); sa6.Register(c); hh6.Register(c); }
            for (int u = 10; u >= 1; u--) Assert(sa6.AdmitNext().Urgency == u && hh6.AdmitNext().Urgency == u, "Azalan giris xetasi");
            Console.WriteLine("  [PASS] 6. Ters siralanmis (azalan) giris testi");

            // 7. Carpaz yoxlama (500 tesadufi xeste: SortedArray == Heap+Hash)
            var rng = new Random(42);
            var sa7 = new SortedArrayEmergency();
            var hh7 = new HeapHashEmergency();
            for (int i = 1; i <= 500; i++)
            {
                var c = new EmergencyCase("R" + rng.Next(300), "X", rng.Next(1, 11), i);
                sa7.Register(c); hh7.Register(c);
            }
            while (sa7.WaitingCount > 0)
            {
                var a = sa7.AdmitNext(); var b = hh7.AdmitNext();
                Assert(a.ArrivalOrder == b.ArrivalOrder && a.Urgency == b.Urgency, "Carpaz yoxlama ferqi");
            }
            Console.WriteLine("  [PASS] 7. Carpaz dogrulama (500 tesadufi xeste)");

            // 8. I Hisse modullari (Lab 1-4: LinkedList, Stack, Queue, Sort, Hash, BST)
            var list = new SinglyLinkedList();
            list.AddLast(10); list.AddLast(20); list.AddFirst(5); list.InsertAfter(10, 15);
            Assert(list.GetMin() == 5 && list.GetMax() == 20 && list.Search(15), "Lab 1 LinkedList xetasi");
            list.Delete(15); list.Reverse();
            Assert(list.Count == 3 && !list.Search(15), "Lab 1 Delete/Reverse xetasi");

            var st = new UndoStack(); st.Push("1"); st.Push("2");
            Assert(st.Pop() == "2" && st.Pop() == "1", "Lab 2 Stack xetasi");

            var q = new PrintQueue(); q.Enqueue("Ali"); q.Enqueue("Veli");
            Assert(q.Dequeue() == "Ali" && q.Dequeue() == "Veli", "Lab 2-3 Queue xetasi");

            int[] m = { 4, -1, 0, 4, 2 }, k = { 4, -1, 0, 4, 2 };
            SimpleSorts.MergeSort(m); SimpleSorts.QuickSort(k);
            Assert(m[0] == -1 && m[4] == 4 && k[0] == -1 && k[4] == 4, "Sort xetasi");

            var ht = new SeparateChainingHash(7);
            for (int i = 0; i < 15; i++) ht.Put("ISBN" + i, "Kitab" + i);
            Assert(ht.Get("ISBN5") == "Kitab5" && ht.Remove("ISBN5") && ht.Get("ISBN5") == null, "Lab 4 SeparateChaining xetasi");

            var oa = new OpenAddressingHash(11);
            oa.Insert("10.0.0.1"); oa.Insert("10.0.0.2"); oa.Remove("10.0.0.1");
            Assert(!oa.Contains("10.0.0.1") && oa.Contains("10.0.0.2"), "Lab 4 OpenAddressing/LazyDeletion xetasi");

            var bst = new SimpleBST(); bst.Insert(50, "A"); bst.Insert(20, "B"); bst.Insert(70, "C");
            Assert(bst.Delete(50) && bst.InOrderKeys().Length == 2, "BST xetasi");
            Console.WriteLine("  [PASS] 8. I Hisse (Lab 1-4: LinkedList, Stack, Queue, Sort, Hash, BST) testleri\n");
        }

        // 4-cu Bolme: Empirik Benchmark (N = 1,000, 10,000, 100,000)
        static void RunBenchmark()
        {
            Console.WriteLine("=== BENCHMARK (Stopwatch, ms) ===");
            int[] sizes = { 1000, 10000, 100000 };
            foreach (int n in sizes)
            {
                var rng = new Random(42);
                var data = new EmergencyCase[n];
                int pool = (int)(n * 0.8);
                for (int i = 0; i < n; i++)
                {
                    int id = i < pool ? i : rng.Next(pool);
                    data[i] = new EmergencyCase($"AZE{id:D6}", "X" + id, rng.Next(1, 11), i + 1);
                }
                var queries = new string[1000];
                for (int i = 0; i < 1000; i++) queries[i] = data[rng.Next(n)].FinCode;

                var sa = new SortedArrayEmergency();
                var sw = Stopwatch.StartNew();
                for (int i = 0; i < n; i++) sa.Register(data[i]);
                double saReg = sw.Elapsed.TotalMilliseconds;
                sw.Restart();
                for (int i = 0; i < 1000; i++) sa.FindByFin(queries[i]);
                double saFind = sw.Elapsed.TotalMilliseconds;
                sw.Restart();
                while (sa.WaitingCount > 0) sa.AdmitNext();
                double saAdmit = sw.Elapsed.TotalMilliseconds;

                var hh = new HeapHashEmergency();
                sw.Restart();
                for (int i = 0; i < n; i++) hh.Register(data[i]);
                double hhReg = sw.Elapsed.TotalMilliseconds;
                sw.Restart();
                for (int i = 0; i < 1000; i++) hh.FindByFin(queries[i]);
                double hhFind = sw.Elapsed.TotalMilliseconds;
                sw.Restart();
                while (hh.WaitingCount > 0) hh.AdmitNext();
                double hhAdmit = sw.Elapsed.TotalMilliseconds;

                Console.WriteLine($"N={n,6} | SA(Reg={saReg:F1}, Find={saFind:F1}, Admit={saAdmit:F1}) ms | HH(Reg={hhReg:F1}, Find={hhFind:F1}, Admit={hhAdmit:F1}) ms");
            }
        }
    }
}
