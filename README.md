# VSA — Fərdi Tətbiqi Portfolio və Mini-Case Layihəsi

- **Universitet:** Qarabağ Universiteti, Mühəndislik Fakültəsi
- **Fənn:** Verilənlərin Strukturu və Alqoritmlər (VSA)
- **Tələbə:** Fəqan Tahirli (Qrup: KOM25)
- **Müəllim:** Şamil Hümbətov
- **Tarix:** 20 dekabr 2026

**Semestr boyu laboratoriya işlərim:**
- **Lab 1** — Singly Linked List (`Part1_Portfolio.cs`)
- **Lab 2** — Linked List, Stack, Queue ([VSA-LAB2-hw](https://github.com/tahirlifeqan/VSA-LAB2-hw) · `Part1_Portfolio.cs`)
- **Lab 3** — Queue və Prioritetli Növbə (`Part1_Portfolio.cs` · `Part2_EmergencySystem.cs`)
- **Lab 4** — Hash Tables: Separate Chaining & Open Addressing ([VSA_LAB4](https://github.com/Frida48/VSA_LAB4) · `Part1_Portfolio.cs`)

---

## Fayllar (qısa və səliqəli)

- `Part1_Portfolio.cs` — **I Hissə:** 4 əsas mövzu (Linked List / Stack / Queue, Merge & Quick Sort, Hash Table, BST)
- `Part2_EmergencySystem.cs` — **II Hissə (Variant A):** Şəhər Təcili Yardım Sistemi (Sıralı Massiv vs Max-Heap + Heş Cədvəli)
- `Program.cs` — 8 Unit/Edge-Case testi və benchmark icrası
- `benchmark.py` — `N = 1,000 / 10,000 / 100,000` real ölçmə və SVG qrafik çıxarışı
- `results/` — ölçmə cədvəli (`benchmark_results.csv`) və 3 qrafik

---

## I Hissə: Praktik Kodlaşdırma Portfoliosu (Lab 1–4 və 4 Mövzu)

Bütün strukturları hazır `List`, `Dictionary`, `PriorityQueue`, `Array.Sort` istifadə etmədən özüm sıfırdan yazmışam (`Part1_Portfolio.cs`):
1. **Xətti strukturlar (Lab 1, Lab 2, Lab 3):**
   - **Lab 1:** `SinglyLinkedList` (`AddFirst`, `AddLast`, `InsertAfter`, `Search`, `Delete`, `GetMin`, `GetMax`, yerində `Reverse`).
   - **Lab 2–3:** `UndoStack` (LIFO, `Push`/`Pop` $O(1)$) və `PrintQueue` (FIFO, `Enqueue`/`Dequeue` $O(1)$).
2. **Rekursiv və çeşidləmə:** `SimpleSorts.MergeSort` (sabit, $\Theta(n \log n)$) və `SimpleSorts.QuickSort` (orta elementi pivot seçməklə).
3. **Axtarış / Heş strukturu (Lab 4):**
   - **Tapşırıq 1:** `SeparateChainingHash` — Polinom heş ($a=37$) + MAD sıxışdırma + dinamik böyümə ($\lambda \ge 1.0$) və kiçilmə ($\lambda < 0.25$).
   - **Tapşırıq 2:** `OpenAddressingHash` — Quadratic Probing ($H_i = (H_{i-1} + 2i - 1) \bmod N$) + `DELETED` (Lazy Deletion) + Rehash ($\lambda > 0.5$).
4. **Qeyri-xətti struktur:** `SimpleBST` — əlavə etmə, axtarış, 0/1/2 uşaqlı silmə və In-Order sıralı çıxış.

---

## II Hissə: Mini-Case — Variant A (Şəhər Təcili Yardım Sistemi)

### 1. Problem Analizi və Struktur Seçimi (2.0 bal)

Təcili yardım şöbəsində eyni anda iki iş görülməlidir:
1. Təcililik dərəcəsi (1–10) ən yüksək olan xəstəni dərhal qəbul etmək (eyni təcililikdə əvvəl gələn birinci girməlidir — FIFO).
2. FİN-kod yazıldıqda xəstənin əvvəlki tarixçəsini tez tapmaq.

**Yaddaş-zaman kompromisi (Time-Space Trade-off):**
- **Standart Sıralı Massiv:** Əlavə pointer yaddaşı aparmır, amma hər yeni xəstə əlavə olunanda elementləri sağa sürüşdürmək $O(N)$ vaxt aparır ($N$ xəstə üçün $O(N^2)$). Massiv təcililiyə görə sıralı olduğu üçün FİN axtarışı da $O(N)$ xətti gəzinti ilə olur.
- **Max-Heap + Heş Cədvəli:** Heş cədvəlinə görə biraz artıq RAM işlədir (~1.5–2 dəfə), əvəzində qeydiyyat və qəbul $O(\log N)$, FİN axtarışı isə orta hesabla $\Theta(1)$ olur. 100 min xəstədə bir neçə MB RAM itirmək saniyələr qazanmağın yanında tam məntiqli seçimdir.

### 2. Mənbə Kodu və Sənədləşdirmə (2.5 bal)

`Part2_EmergencySystem.cs` faylında iki sistem müqayisə olunur:
- `SortedArrayEmergency`: ikili axtarışla yeri tapıb sağa sürüşdürür, en təcili xəstə sonda durduğu üçün `AdmitNext()` $O(1)$ olur, `FindByFin()` xətti axtarış edir.
- `HeapHashEmergency`:
  - `PatientMaxHeap`: 0-indeksli massivdə `SiftUp` / `SiftDown`. Eyni təcililikdə FIFO pozulmasın deyə `ArrivalOrder` ilə müqayisə olunur.
  - `PatientFinHashTable`: Separate Chaining + Polinom Heş ($a=37$) + MAD düsturu + dolanda (`load factor >= 1`) sadə ədədə `Rehash`. Eyni FİN bir neçə dəfə gələrsə bütün müraciətləri bağlı siyahıda saxlayır.

### 3. Test Halları — Unit & Edge Cases (1.5 bal)

`Program.cs` daxilində 8 test ssenarisi yazılıb:
1. **Boş struktur:** boş növbədən qəbul `null`, boş FİN axtarışı boş massiv qaytarır.
2. **Tək element:** 1 xəstə qəbul edildikdən sonra növbə boşalır, amma tarixçəsi qalır.
3. **Təkrarlanan açarlar:** eyni təcililikli (5) 4 xəstə gəlmə sırası ilə (`#1..#4`) çıxır və eyni FİN-in 2 müraciəti itmir.
4. **Mənfi və sıfır dəyərlər:** `{0, -5, 10, -1, 0, 3}` sərhəd halları xətasız sıralanır.
5. **Artıq sıralanmış giriş:** `1 -> 10` artan girişdə hər iki sistem eyni nəticə verir.
6. **Tərs sıralanmış giriş:** `10 -> 1` azalan girişdə hər iki sistem eyni nəticə verir.
7. **Çarpaz yoxlama:** 500 təsadüfi xəstədə `SortedArrayEmergency` və `HeapHashEmergency` tam eyni ardıcıllıqla qəbul edir.
8. **I Hissə modulları:** `PlaylistLinkedList`, `UndoStack`, `PrintQueue`, `MergeSort`, `QuickSort`, `SimpleHashTable`, `SimpleBST` testləri.

### 4. Nəzəri və Empirik Performans Analizi (2.0 bal)

| Əməliyyat | Sıralı Massiv ($\Omega$ / $\Theta$ / $O$) | Max-Heap + Heş ($\Omega$ / $\Theta$ / $O$) |
|---|---|---|
| Qeydiyyat (`Register`) | $\Omega(1)$ / $\Theta(N)$ / $O(N)$ | $\Omega(1)$ / $\Theta(\log N)$ / $O(N)$ *(amortizasiya $O(\log N)$)* |
| Qəbul (`AdmitNext`) | $\Theta(1)$ | $\Omega(1)$ / $\Theta(\log N)$ / $O(\log N)$ |
| FİN axtarış (`FindByFin`) | $\Theta(N)$ | $\Omega(1)$ / $\Theta(1+k)$ / $O(N)$ |
| $N$ qeydiyyat + $N$ qəbul | $\Theta(N^2)$ | $\Theta(N \log N)$ |

**Empirik nəticələr** (`seed = 42`, hər $N$ üçün $N$ qeydiyyat + 1,000 FİN axtarışı + $N$ qəbul):

| $N$ | SA Qeydiyyat (ms) | HH Qeydiyyat (ms) | SA FİN Axtarış (ms) | HH FİN Axtarış (ms) | SA Cəm (ms) | HH Cəm (ms) | FİN Fərqi |
|---:|---:|---:|---:|---:|---:|---:|---:|
| **1,000** | 1.22 | 4.69 | 26.44 | 1.40 | 27.79 | 8.16 | **18.9×** |
| **10,000** | 35.53 | 67.14 | 629.24 | 2.02 | 666.20 | 132.83 | **311.5×** |
| **100,000** | 2,360.18 | 1,636.49 | 9,987.55 | 3.97 | 12,407.16 | 3,054.49 | **2,515.8×** |

Kiçik $N$-də (1,000–10,000) massivin yaddaşda bitişik olması səbəbindən qeydiyyat hissəsi nisbətən tez işləsə də, $N = 100\,000$-də $O(N^2)$ kəskin ağırlaşır. FİN axtarışında isə Heş Cədvəli **9,987 ms** əvəzinə cəmi **3.97 ms** çəkdi (**2,516 dəfə** sürətli).

![Qeydiyyat](results/chart_register.svg)
![FIN Axtaris](results/chart_lookup.svg)
![Umumi](results/chart_total.svg)

### 5. Texniki Refleksiya və AI Şəffaflıq Bəyanatı (2.0 bal)

**Texniki refleksiya:**
- *Əsas qarşılaşdığım buglar:* (1) Max-Heap-də eyni təcililikli xəstələrin gəlmə sırası qarışırdı — `ArrivalOrder` əlavə edib həll etdim. (2) Polinom heşdə böyük ədəd daşmasının (overflow) qarşısını almaq üçün `ulong` və `(h % P)` istifadə etdim. (3) Öz kompüterimdə Windows Smart App Control yeni kompilasiya olunmuş `.dll`-in işləməsinə icazə vermədiyi üçün C# kodunu `dotnet build -c Release` ilə 0 xəta ilə yoxladım, vaxt ölçmələrini isə eyni alqoritmlərlə `benchmark.py` üzərindən çıxardım.
- *$N > 10^7$ üçün necə optimallaşdırardım?* Təcililik yalnız 1–10 arası olduğuna görə 10 dənə adi FIFO növbəsi (Bucket Queue) qursaq həm qeydiyyat, həm qəbul **$O(1)$** olar. 10 milyondan çox xəstə tarixçəsi RAM-a sığmayacağı üçün FİN-ə görə bölünmüş verilənlər bazası (məs. Redis/RocksDB) və olmayan FİN-ləri tez kəsmək üçün Bloom Filter əlavə edərdim.

**AI Şəffaflıq Bəyanatı:**
Bu işdə **Gemini (Antigravity)** köməkçisindən istifadə etmişəm:
- *Hansı hissələrdə:* Layihənin strukturunu sadələşdirmək, 8 unit/edge-case test ssenarisini yoxlamaq, benchmark qrafiklərini SVG kimi çəkmək və hesabatı səliqəyə salmaq.
- *Sorğular:* *"Max-Heap-də eyni təcililikli xəstələrdə FIFO-nu necə qoruyum?"*, *"Hazır kitabxana olmadan C#-da Sorted Array vs Max-Heap + Hash Table kodunu sadə şəkildə qur"*, *"N=1000, 10000, 100000 benchmark qrafiklərini çıxar."*

---

## İşə salmaq

```bash
dotnet run -c Release
# və ya benchmark + qrafiklər üçün:
python benchmark.py
```
