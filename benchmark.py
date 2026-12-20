import csv
import math
import os
import random
import time

# ==============================================================================
# Variant A: Şəhər Təcili Yardım və Prioritet İdarəetmə Sistemi
# Empirik Benchmark (time.perf_counter) & SVG Qrafik Generatoru
# Qeyd: Hazır heapq, bisect, dict kitabxanalarından istifadə EDİLMİR.
# ==============================================================================

class EmergencyCase:
    __slots__ = ("fin_code", "patient_name", "urgency", "arrival_seq", "symptoms")

    def __init__(self, fin_code: str, patient_name: str, urgency: int, arrival_seq: int, symptoms: str = "Müayinə"):
        self.fin_code = fin_code
        self.patient_name = patient_name
        self.urgency = urgency
        self.arrival_seq = arrival_seq
        self.symptoms = symptoms

    def has_higher_priority_than(self, other: "EmergencyCase") -> bool:
        if self.urgency != other.urgency:
            return self.urgency > other.urgency
        return self.arrival_seq < other.arrival_seq


class SortedArrayEmergencySystem:
    """Yanaşma 1: Standart Sıralı Massiv (Enqueue O(N) sürüşdürmə, Admit O(1), FIN Axtarış O(N))."""

    def __init__(self):
        self._queue = []
        self._history = []

    @property
    def waiting_count(self) -> int:
        return len(self._queue)

    def register_patient(self, patient: EmergencyCase) -> None:
        # Artan prioritet sırası: ən təcili xəstə sondadır (Pop = O(1))
        low, high = 0, len(self._queue)
        u = patient.urgency
        seq = patient.arrival_seq
        q = self._queue
        while low < high:
            mid = (low + high) // 2
            m = q[mid]
            if (u > m.urgency) or (u == m.urgency and seq < m.arrival_seq):
                low = mid + 1
            else:
                high = mid
        # O(N) sürüşdürmə ilə yerləşdirmə
        q.insert(low, patient)
        self._history.append(patient)

    def admit_most_urgent(self):
        if not self._queue:
            return None
        return self._queue.pop()

    def find_history_by_fin(self, fin_code: str):
        # O(N) xətti axtarış
        return [rec for rec in self._history if rec.fin_code == fin_code]


class CustomMaxHeap:
    """Sıfırdan İkili Max-Heap (Push O(log N), PopMax O(log N), Peek O(1))."""

    def __init__(self):
        self._heap = []

    @property
    def count(self) -> int:
        return len(self._heap)

    def push(self, item: EmergencyCase) -> None:
        heap = self._heap
        heap.append(item)
        idx = len(heap) - 1
        while idx > 0:
            parent = (idx - 1) // 2
            if heap[idx].has_higher_priority_than(heap[parent]):
                heap[idx], heap[parent] = heap[parent], heap[idx]
                idx = parent
            else:
                break

    def pop_max(self):
        heap = self._heap
        n = len(heap)
        if n == 0:
            return None
        max_item = heap[0]
        last = heap.pop()
        n -= 1
        if n > 0:
            heap[0] = last
            idx = 0
            while True:
                left = 2 * idx + 1
                right = 2 * idx + 2
                best = idx
                if left < n and heap[left].has_higher_priority_than(heap[best]):
                    best = left
                if right < n and heap[right].has_higher_priority_than(heap[best]):
                    best = right
                if best != idx:
                    heap[idx], heap[best] = heap[best], heap[idx]
                    idx = best
                else:
                    break
        return max_item


class BucketEntry:
    __slots__ = ("fin_code", "records", "next")

    def __init__(self, fin_code: str, first_record: EmergencyCase, next_entry=None):
        self.fin_code = fin_code
        self.records = [first_record]
        self.next = next_entry


class CustomFinHashTable:
    """Sıfırdan Separate Chaining Heş Cədvəli (Polinom Heş a=37 + MAD sıxışdırma + Dinamik Rehash)."""

    PRIME_P = 109345121
    SCALE_A = 374123
    SHIFT_B = 82917

    def __init__(self, initial_capacity: int = 67):
        self._capacity = self._next_prime(max(11, initial_capacity))
        self._buckets = [None] * self._capacity
        self._unique = 0

    @staticmethod
    def _is_prime(n: int) -> bool:
        if n <= 1:
            return False
        if n <= 3:
            return True
        if n % 2 == 0 or n % 3 == 0:
            return False
        i = 5
        while i * i <= n:
            if n % i == 0 or n % (i + 2) == 0:
                return False
            i += 6
        return True

    @classmethod
    def _next_prime(cls, n: int) -> int:
        if n <= 2:
            return 2
        if n % 2 == 0:
            n += 1
        while not cls._is_prime(n):
            n += 2
        return n

    def _compress(self, key: str) -> int:
        h = 0
        for ch in key:
            h = (h * 37 + ord(ch)) & 0xFFFFFFFFFFFFFFFF
        k_mod_p = h % self.PRIME_P
        mad = (self.SCALE_A * k_mod_p + self.SHIFT_B) % self.PRIME_P
        return mad % self._capacity

    def add_record(self, record: EmergencyCase) -> None:
        idx = self._compress(record.fin_code)
        curr = self._buckets[idx]
        while curr is not None:
            if curr.fin_code == record.fin_code:
                curr.records.append(record)
                return
            curr = curr.next
        self._buckets[idx] = BucketEntry(record.fin_code, record, self._buckets[idx])
        self._unique += 1
        if self._unique >= self._capacity:
            self._rehash(self._next_prime(self._capacity * 2))

    def find_history_by_fin(self, fin_code: str):
        idx = self._compress(fin_code)
        curr = self._buckets[idx]
        while curr is not None:
            if curr.fin_code == fin_code:
                return curr.records
            curr = curr.next
        return []

    def _rehash(self, new_capacity: int) -> None:
        old_buckets = self._buckets
        self._capacity = new_capacity
        self._buckets = [None] * new_capacity
        for entry in old_buckets:
            while entry is not None:
                nxt = entry.next
                idx = self._compress(entry.fin_code)
                entry.next = self._buckets[idx]
                self._buckets[idx] = entry
                entry = nxt


class HeapHashEmergencySystem:
    """Yanaşma 2: Binary Max-Heap + Separate Chaining Heş Cədvəli."""

    def __init__(self):
        self._heap = CustomMaxHeap()
        self._hash = CustomFinHashTable()

    @property
    def waiting_count(self) -> int:
        return self._heap.count

    def register_patient(self, patient: EmergencyCase) -> None:
        self._heap.push(patient)
        self._hash.add_record(patient)

    def admit_most_urgent(self):
        return self._heap.pop_max()

    def find_history_by_fin(self, fin_code: str):
        return self._hash.find_history_by_fin(fin_code)


def generate_dataset(n: int, seed: int = 42):
    rng = random.Random(seed)
    unique_pool = max(1, int(n * 0.8))
    data = []
    for i in range(n):
        fin_id = i if i < unique_pool else rng.randrange(0, unique_pool)
        data.append(EmergencyCase(f"AZE{fin_id:06d}", f"Xəstə_{fin_id}", rng.randint(1, 10), i + 1))
    return data


def generate_queries(dataset, count: int = 1000, seed: int = 99):
    rng = random.Random(seed)
    n = len(dataset)
    return [
        f"NONEXIST{i:05d}" if i % 5 == 0 else dataset[rng.randrange(0, n)].fin_code
        for i in range(count)
    ]


def run_unit_verification():
    # Çarpaz doğrulama (500 təsadüfi xəstə)
    data = generate_dataset(500, seed=12345)
    sa = SortedArrayEmergencySystem()
    hh = HeapHashEmergencySystem()
    for p in data:
        sa.register_patient(p)
        hh.register_patient(p)
    while sa.waiting_count > 0:
        a = sa.admit_most_urgent()
        b = hh.admit_most_urgent()
        assert a.arrival_seq == b.arrival_seq and a.urgency == b.urgency and a.fin_code == b.fin_code
    assert hh.waiting_count == 0
    print("[PASS] Python çarpaz doğrulama (500 təsadüfi xəstə, SortedArray == Heap+Hash)")


def benchmark_size(n: int, lookup_queries: int = 1000):
    dataset = generate_dataset(n)
    queries = generate_queries(dataset, lookup_queries)

    # 1. Sorted Array
    sa = SortedArrayEmergencySystem()
    t0 = time.perf_counter()
    for p in dataset:
        sa.register_patient(p)
    sa_reg_ms = (time.perf_counter() - t0) * 1000.0

    t0 = time.perf_counter()
    sa_hits = sum(len(sa.find_history_by_fin(q)) for q in queries)
    sa_lookup_ms = (time.perf_counter() - t0) * 1000.0

    t0 = time.perf_counter()
    sa_admitted = 0
    while sa.waiting_count > 0:
        sa.admit_most_urgent()
        sa_admitted += 1
    sa_admit_ms = (time.perf_counter() - t0) * 1000.0

    # 2. Heap + Hash
    hh = HeapHashEmergencySystem()
    t0 = time.perf_counter()
    for p in dataset:
        hh.register_patient(p)
    hh_reg_ms = (time.perf_counter() - t0) * 1000.0

    t0 = time.perf_counter()
    hh_hits = sum(len(hh.find_history_by_fin(q)) for q in queries)
    hh_lookup_ms = (time.perf_counter() - t0) * 1000.0

    t0 = time.perf_counter()
    hh_admitted = 0
    while hh.waiting_count > 0:
        hh.admit_most_urgent()
        hh_admitted += 1
    hh_admit_ms = (time.perf_counter() - t0) * 1000.0

    assert sa_admitted == hh_admitted == n
    assert sa_hits == hh_hits

    sa_total = sa_reg_ms + sa_lookup_ms + sa_admit_ms
    hh_total = hh_reg_ms + hh_lookup_ms + hh_admit_ms
    return {
        "N": n,
        "SA_Register_ms": sa_reg_ms,
        "SA_Admit_ms": sa_admit_ms,
        "SA_Lookup_ms": sa_lookup_ms,
        "SA_Total_ms": sa_total,
        "HH_Register_ms": hh_reg_ms,
        "HH_Admit_ms": hh_admit_ms,
        "HH_Lookup_ms": hh_lookup_ms,
        "HH_Total_ms": hh_total,
        "Speedup_Total": sa_total / hh_total if hh_total > 0 else 0.0,
    }


def make_grouped_bar_svg(path, title, subtitle, rows, sa_key, hh_key, y_label="İcra müddəti (ms) — loqarifmik şkala"):
    w, h = 760, 420
    ml, mr, mt, mb = 85, 40, 75, 75
    pw, ph = w - ml - mr, h - mt - mb

    # Loqarifmik şkala (0.1 ms-dən max dəyərə qədər) ki, həm 0.5 ms, həm 5000 ms aydın görünsün
    all_vals = [max(0.05, r[sa_key]) for r in rows] + [max(0.05, r[hh_key]) for r in rows]
    max_val = max(all_vals)
    min_exp = -1  # 0.1 ms
    max_exp = int(math.ceil(math.log10(max_val * 1.4)))
    if max_exp <= min_exp:
        max_exp = min_exp + 2

    def y_pos(val):
        lv = math.log10(max(0.1, val))
        frac = (lv - min_exp) / (max_exp - min_exp)
        return mt + ph * (1.0 - frac)

    lines = [
        f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}" style="font-family: Segoe UI, Arial, sans-serif; background: #ffffff;">',
        f'  <rect x="0" y="0" width="{w}" height="{h}" rx="10" fill="#ffffff" stroke="#e2e8f0" stroke-width="1"/>',
        f'  <text x="{w/2}" y="28" text-anchor="middle" font-size="16" font-weight="700" fill="#0f172a">{title}</text>',
        f'  <text x="{w/2}" y="48" text-anchor="middle" font-size="12" fill="#64748b">{subtitle}</text>',
    ]

    # Grid lines (log powers of 10)
    for exp in range(min_exp, max_exp + 1):
        val = 10 ** exp
        y = y_pos(val)
        label = f"{val:g}"
        lines.append(f'  <line x1="{ml}" y1="{y:.1f}" x2="{w-mr}" y2="{y:.1f}" stroke="#e2e8f0" stroke-dasharray="4,4"/>')
        lines.append(f'  <text x="{ml-10}" y="{y+4:.1f}" text-anchor="end" font-size="11" fill="#475569">{label} ms</text>')

    # Axes
    lines.append(f'  <line x1="{ml}" y1="{mt}" x2="{ml}" y2="{mt+ph}" stroke="#334155" stroke-width="1.5"/>')
    lines.append(f'  <line x1="{ml}" y1="{mt+ph}" x2="{w-mr}" y2="{mt+ph}" stroke="#334155" stroke-width="1.5"/>')
    lines.append(f'  <text x="20" y="{mt + ph/2}" text-anchor="middle" font-size="12" font-weight="600" fill="#334155" transform="rotate(-90 20 {mt + ph/2})">{y_label}</text>')

    # Bars
    group_w = pw / len(rows)
    bar_w = min(58, group_w * 0.28)
    gap = 10

    for idx, r in enumerate(rows):
        cx = ml + group_w * (idx + 0.5)
        sa_v = r[sa_key]
        hh_v = r[hh_key]

        sa_y = y_pos(sa_v)
        hh_y = y_pos(hh_v)
        base_y = mt + ph

        # SA bar (coral red)
        sa_x = cx - bar_w - gap / 2
        lines.append(f'  <rect x="{sa_x:.1f}" y="{sa_y:.1f}" width="{bar_w:.1f}" height="{max(2, base_y - sa_y):.1f}" rx="4" fill="#ef4444"/>')
        lines.append(f'  <text x="{sa_x + bar_w/2:.1f}" y="{sa_y - 6:.1f}" text-anchor="middle" font-size="11" font-weight="700" fill="#b91c1c">{sa_v:.2f}</text>')

        # HH bar (emerald/teal)
        hh_x = cx + gap / 2
        lines.append(f'  <rect x="{hh_x:.1f}" y="{hh_y:.1f}" width="{bar_w:.1f}" height="{max(2, base_y - hh_y):.1f}" rx="4" fill="#0d9488"/>')
        lines.append(f'  <text x="{hh_x + bar_w/2:.1f}" y="{hh_y - 6:.1f}" text-anchor="middle" font-size="11" font-weight="700" fill="#0f766e">{hh_v:.2f}</text>')

        # X label + speedup badge
        ratio = sa_v / hh_v if hh_v > 0 else 0
        lines.append(f'  <text x="{cx:.1f}" y="{base_y + 20}" text-anchor="middle" font-size="12" font-weight="700" fill="#0f172a">N = {r["N"]:,}</text>')
        lines.append(f'  <text x="{cx:.1f}" y="{base_y + 37}" text-anchor="middle" font-size="11" fill="#0f766e">({ratio:.1f}x sürətli)</text>')

    # Legend
    lx = w - mr - 330
    ly = h - 22
    lines.append(f'  <rect x="{lx}" y="{ly-10}" width="12" height="12" rx="2" fill="#ef4444"/>')
    lines.append(f'  <text x="{lx+18}" y="{ly}" font-size="12" fill="#334155">Sıralı Massiv (Sorted Array)</text>')
    lines.append(f'  <rect x="{lx+185}" y="{ly-10}" width="12" height="12" rx="2" fill="#0d9488"/>')
    lines.append(f'  <text x="{lx+203}" y="{ly}" font-size="12" fill="#334155">Max-Heap + Heş Cədvəli</text>')
    lines.append("</svg>")

    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))


def main():
    base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    results_dir = os.path.join(base_dir, "Results")
    os.makedirs(results_dir, exist_ok=True)

    run_unit_verification()

    sizes = [1000, 10000, 100000]
    rows = []
    print("\nEMPİRİK BENCHMARK NƏTİCƏLƏRİ (time.perf_counter, ms):")
    print(f"{'N':>8} | {'SA Qeyd':>10} | {'HH Qeyd':>10} | {'SA Axt(1k)':>10} | {'HH Axt(1k)':>10} | {'SA Cəm':>10} | {'HH Cəm':>10} | {'Sürətlənmə':>10}")
    print("-" * 96)
    for n in sizes:
        r = benchmark_size(n)
        rows.append(r)
        print(
            f"{r['N']:>8} | {r['SA_Register_ms']:>10.2f} | {r['HH_Register_ms']:>10.2f} | "
            f"{r['SA_Lookup_ms']:>10.2f} | {r['HH_Lookup_ms']:>10.2f} | "
            f"{r['SA_Total_ms']:>10.2f} | {r['HH_Total_ms']:>10.2f} | {r['Speedup_Total']:>9.1f}x"
        )

    csv_path = os.path.join(results_dir, "benchmark_results.csv")
    with open(csv_path, "w", newline="", encoding="utf-8") as f:
        writer = csv.DictWriter(f, fieldnames=list(rows[0].keys()))
        writer.writeheader()
        for r in rows:
            writer.writerow({k: (round(v, 4) if isinstance(v, float) else v) for k, v in r.items()})

    make_grouped_bar_svg(
        os.path.join(results_dir, "chart_register_comparison.svg"),
        "Xəstə Qeydiyyatı (Register) Müddəti Müqayisəsi",
        "N müraciətin növbəyə və tarixçəyə əlavə edilməsi: O(N²) vs O(N log N)",
        rows, "SA_Register_ms", "HH_Register_ms"
    )
    make_grouped_bar_svg(
        os.path.join(results_dir, "chart_lookup_comparison.svg"),
        "FİN-Kod Üzrə Tarixçə Axtarışı Müddəti (1,000 Sorğu)",
        "Xətti Axtarış O(N) vs Separate Chaining Heş Cədvəli Θ(1)",
        rows, "SA_Lookup_ms", "HH_Lookup_ms"
    )
    make_grouped_bar_svg(
        os.path.join(results_dir, "chart_total_workflow.svg"),
        "Ümumi Sistem Cavab Müddəti (Qeydiyyat + 1,000 Axtarış + Qəbul)",
        "Standart Sıralı Massiv vs Prioritet Növbəsi (Max-Heap) + Heş Cədvəli",
        rows, "SA_Total_ms", "HH_Total_ms"
    )
    print(f"\nCSV və 3 SVG qrafik yaradıldı: {results_dir}")


if __name__ == "__main__":
    main()
