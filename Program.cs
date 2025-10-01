// See https://aka.ms/new-console-template for more information

// 列舉
enum Gender { Male, Female, Other }
// 結構
struct Point { public int X; public int Y; }
// 類別
class Student { public string Name; public int Age; }

namespace D11416158
{
    class Program
    {
        static void Main(string[] args)
        {
            // 基本型別
            int age = 20; // 整數型別，表示年齡
            long population = 8000000; // 長整數型別，表示人口
            short year = 2024; // 短整數型別，表示年份
            byte level = 5; // 位元組型別，表示等級
            float temperature = 36.6f; // 單精度浮點型別，表示溫度
            double pi = 3.14159; // 雙精度浮點型別，表示圓周率
            decimal price = 199.99m; // 高精度小數型別，表示價格
            char grade = 'A'; // 字元型別，表示成績
            string name = "資管系學生"; // 字串型別，表示姓名
            bool isActive = true; // 布林型別，表示是否啟用

            // 進階型別
            DateTime createdDate = DateTime.Now; // 日期時間型別，表示建立日期
            TimeSpan duration = TimeSpan.FromHours(2); // 時間間隔型別，表示持續時間
            object obj = new object(); // 物件型別
            Guid guid = Guid.NewGuid(); // 全域唯一識別碼型別
            uint unsignedInt = 100u; // 無號整數型別
            ulong unsignedLong = 1000ul; // 無號長整數型別
            ushort unsignedShort = 10; // 無號短整數型別
            sbyte signedByte = -8; // 有號位元組型別

            // 陣列
            int[] scores = { 90, 80, 70 }; // 整數陣列
            string[] emails = { "a@b.com", "c@d.com" }; // 字串陣列

            // 集合
            List<int> studentIds = new List<int> { 1, 2, 3 }; // 整數清單
            List<string> productList = new List<string> { "筆電", "滑鼠" }; // 字串清單
            Dictionary<string, int> gradeDict = new Dictionary<string, int> { { "Tom", 90 }, { "Amy", 85 } }; // 字典
            HashSet<string> tags = new HashSet<string> { "C#", ".NET" }; // 集合
            Queue<string> queue = new Queue<string>(); // 佇列
            Stack<double> stack = new Stack<double>(); // 堆疊

            // 元組
            var tuple1 = (1, "A"); // 匿名元組
            Tuple<int, string> tuple2 = new Tuple<int, string>(2, "B"); // Tuple類型元組
            KeyValuePair<string, int> kvp = new KeyValuePair<string, int>("key", 123); // 鍵值對

            // Nullable 型別
            int? optionalAge = null; // 可空整數
            double? optionalScore = 88.5; // 可空浮點數

            // dynamic 型別
            dynamic anything = "Hello"; // 動態型別

            Gender myGender = Gender.Male; // 列舉型別
            Point p = new Point { X = 1, Y = 2 }; // 結構型別
            Student student = new Student { Name = "小明", Age = 18 }; // 類別型別

            // 其他常見變數
            string address = "台北市";
            string phoneNumber = "0912345678";
            string message = "歡迎學習C#";
            string result = "成功";
            string flag = "Y";
            string index = "001";
            string total = "100";
            string balance = "5000";
            string orderAmount = "2500";
            string userId = "D11416158";
            string email = "student@school.edu.tw";
            string height = "170";
            string weight = "60";
            string count = "10";
            string itemList = "書籍";
            string studentList = "學生";
            string gradeList = "A,B,C";
            string isAdmin = "false";

            // 額外型別與變數
            uint[] uintArray = { 1u, 2u, 3u };
            List<double> doubleList = new List<double> { 1.1, 2.2, 3.3 };
            Dictionary<int, string> idNameDict = new Dictionary<int, string> { { 1, "Tom" }, { 2, "Amy" } };
            HashSet<int> intSet = new HashSet<int> { 1, 2, 3 };
            Queue<int> intQueue = new Queue<int>(new[] { 1, 2, 3 });
            Stack<string> stringStack = new Stack<string>(new[] { "A", "B" });
            bool? isPassed = null;
            char[] charArray = { 'A', 'B', 'C' };
            List<bool> boolList = new List<bool> { true, false };
            Dictionary<string, bool> nameActiveDict = new Dictionary<string, bool> { { "Tom", true }, { "Amy", false } };
            List<Point> pointList = new List<Point> { new Point { X = 1, Y = 2 }, new Point { X = 3, Y = 4 } };
            List<Student> studentObjList = new List<Student> { new Student { Name = "小華", Age = 19 }, new Student { Name = "小美", Age = 20 } };
            var tuple3 = (id: 1, score: 99.5);
            Tuple<string, bool> tuple4 = new Tuple<string, bool>("Tom", true);
            KeyValuePair<int, double> kvp2 = new KeyValuePair<int, double>(2, 88.8);
            DateTime? lastLogin = null;
            TimeSpan? breakTime = TimeSpan.FromMinutes(15);
            object[] objArray = { 1, "A", true };
            List<object> objList = new List<object> { 1, "B", false };
            Dictionary<string, object> dictObj = new Dictionary<string, object> { { "A", 1 }, { "B", false } };
            var tuple5 = (name: "Amy", passed: true);
            List<string[]> listOfStringArrays = new List<string[]> { new[] { "A", "B" }, new[] { "C", "D" } };
            List<List<int>> listOfIntLists = new List<List<int>> { new List<int> { 1, 2 }, new List<int> { 3, 4 } };
            Dictionary<int, List<string>> dictList = new Dictionary<int, List<string>> { { 1, new List<string> { "A", "B" } } };
            var tuple6 = (student: new Student { Name = "小王", Age = 21 }, point: new Point { X = 5, Y = 6 });

            // 詳細輸出每個變數型別、名稱與內容
            Console.WriteLine("--- 基本型別 ---");
            Console.WriteLine($"int age = {age}");
            Console.WriteLine($"long population = {population}");
            Console.WriteLine($"short year = {year}");
            Console.WriteLine($"byte level = {level}");
            Console.WriteLine($"float temperature = {temperature}");
            Console.WriteLine($"double pi = {pi}");
            Console.WriteLine($"decimal price = {price}");
            Console.WriteLine($"char grade = {grade}");
            Console.WriteLine($"string name = {name}");
            Console.WriteLine($"bool isActive = {isActive}");

            Console.WriteLine("--- 進階型別 ---");
            Console.WriteLine($"DateTime createdDate = {createdDate}");
            Console.WriteLine($"TimeSpan duration = {duration}");
            Console.WriteLine($"object obj = {obj}");
            Console.WriteLine($"Guid guid = {guid}");
            Console.WriteLine($"uint unsignedInt = {unsignedInt}");
            Console.WriteLine($"ulong unsignedLong = {unsignedLong}");
            Console.WriteLine($"ushort unsignedShort = {unsignedShort}");
            Console.WriteLine($"sbyte signedByte = {signedByte}");

            Console.WriteLine("--- 陣列 ---");
            Console.WriteLine($"int[] scores = [{string.Join(", ", scores)}]");
            Console.WriteLine($"string[] emails = [{string.Join(", ", emails)}]");

            Console.WriteLine("--- 集合 ---");
            Console.WriteLine($"List<int> studentIds = [{string.Join(", ", studentIds)}]");
            Console.WriteLine($"List<string> productList = [{string.Join(", ", productList)}]");
            Console.WriteLine($"Dictionary<string, int> gradeDict = {{ {string.Join(", ", gradeDict.Select(kv => kv.Key + ":" + kv.Value))} }}");
            Console.WriteLine($"HashSet<string> tags = [{string.Join(", ", tags)}]");
            Console.WriteLine($"Queue<string> queue = [{string.Join(", ", queue)}]");
            Console.WriteLine($"Stack<double> stack = [{string.Join(", ", stack)}]");

            Console.WriteLine("--- 元組 ---");
            Console.WriteLine($"var tuple1 = {tuple1}");
            Console.WriteLine($"Tuple<int, string> tuple2 = ({tuple2.Item1}, {tuple2.Item2})");
            Console.WriteLine($"KeyValuePair<string, int> kvp = ({kvp.Key}, {kvp.Value})");

            Console.WriteLine("--- Nullable 型別 ---");
            Console.WriteLine($"int? optionalAge = {optionalAge}");
            Console.WriteLine($"double? optionalScore = {optionalScore}");

            Console.WriteLine("--- dynamic 型別 ---");
            Console.WriteLine($"dynamic anything = {anything}");

            Console.WriteLine("--- 列舉、結構、類別 ---");
            Console.WriteLine($"Gender myGender = {myGender}");
            Console.WriteLine($"Point p = (X={p.X}, Y={p.Y})");
            Console.WriteLine($"Student student = (Name={student.Name}, Age={student.Age})");

            Console.WriteLine("--- 其他常見變數 ---");
            Console.WriteLine($"string address = {address}");
            Console.WriteLine($"string phoneNumber = {phoneNumber}");
            Console.WriteLine($"string message = {message}");
            Console.WriteLine($"string result = {result}");
            Console.WriteLine($"string flag = {flag}");
            Console.WriteLine($"string index = {index}");
            Console.WriteLine($"string total = {total}");
            Console.WriteLine($"string balance = {balance}");
            Console.WriteLine($"string orderAmount = {orderAmount}");
            Console.WriteLine($"string userId = {userId}");
            Console.WriteLine($"string email = {email}");
            Console.WriteLine($"string height = {height}");
            Console.WriteLine($"string weight = {weight}");
            Console.WriteLine($"string count = {count}");
            Console.WriteLine($"string itemList = {itemList}");
            Console.WriteLine($"string studentList = {studentList}");
            Console.WriteLine($"string gradeList = {gradeList}");
            Console.WriteLine($"string isAdmin = {isAdmin}");

            Console.WriteLine("--- 額外型別與變數 ---");
            Console.WriteLine($"uint[] uintArray = [{string.Join(", ", uintArray)}]");
            Console.WriteLine($"List<double> doubleList = [{string.Join(", ", doubleList)}]");
            Console.WriteLine($"Dictionary<int, string> idNameDict = {{ {string.Join(", ", idNameDict.Select(kv => kv.Key + ":" + kv.Value))} }}");
            Console.WriteLine($"HashSet<int> intSet = [{string.Join(", ", intSet)}]");
            Console.WriteLine($"Queue<int> intQueue = [{string.Join(", ", intQueue)}]");
            Console.WriteLine($"Stack<string> stringStack = [{string.Join(", ", stringStack)}]");
            Console.WriteLine($"bool? isPassed = {isPassed}");
            Console.WriteLine($"char[] charArray = [{string.Join(", ", charArray)}]");
            Console.WriteLine($"List<bool> boolList = [{string.Join(", ", boolList)}]");
            Console.WriteLine($"Dictionary<string, bool> nameActiveDict = {{ {string.Join(", ", nameActiveDict.Select(kv => kv.Key + ":" + kv.Value))} }}");
            Console.WriteLine($"List<Point> pointList = [{string.Join(", ", pointList.Select(pt => $"(X={pt.X},Y={pt.Y})"))}]");
            Console.WriteLine($"List<Student> studentObjList = [{string.Join(", ", studentObjList.Select(st => $"(Name={st.Name},Age={st.Age})"))}]");
            Console.WriteLine($"var tuple3 = {tuple3}");
            Console.WriteLine($"Tuple<string, bool> tuple4 = ({tuple4.Item1}, {tuple4.Item2})");
            Console.WriteLine($"KeyValuePair<int, double> kvp2 = ({kvp2.Key}, {kvp2.Value})");
            Console.WriteLine($"DateTime? lastLogin = {lastLogin}");
            Console.WriteLine($"TimeSpan? breakTime = {breakTime}");
            Console.WriteLine($"object[] objArray = [{string.Join(", ", objArray)}]");
            Console.WriteLine($"List<object> objList = [{string.Join(", ", objList)}]");
            Console.WriteLine($"Dictionary<string, object> dictObj = {{ {string.Join(", ", dictObj.Select(kv => kv.Key + ":" + kv.Value))} }}");
            Console.WriteLine($"var tuple5 = {tuple5}");
            Console.WriteLine($"List<string[]> listOfStringArrays = [{string.Join(", ", listOfStringArrays.Select(arr => $"[{string.Join(", ", arr)}]"))}]");
            Console.WriteLine($"List<List<int>> listOfIntLists = [{string.Join(", ", listOfIntLists.Select(lst => $"[{string.Join(", ", lst)}]"))}]");
            Console.WriteLine($"Dictionary<int, List<string>> dictList = {{ {string.Join(", ", dictList.Select(kv => kv.Key + ": [" + string.Join(", ", kv.Value) + "]"))} }}");
            Console.WriteLine($"var tuple6 = (student: (Name={tuple6.student.Name}, Age={tuple6.student.Age}), point: (X={tuple6.point.X}, Y={tuple6.point.Y}))");
        }
    }
}
