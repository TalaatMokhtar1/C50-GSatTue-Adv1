namespace Assignment10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            // Q1: What is a generic class? Why use generics?

            // - هو كلاس بيتعرف ب Type Parameter (زي T) بدل ما نثبت نوع بيانات واحد،
            //   ولما نعمل منه object بنحدد النوع الحقيقي (زي Container<int>
            //
            // ليه بنستخدم ال Generics؟
            // 1- Code Reusability (إعادة استخدام الكود): بنكتب الكلاس أو الميثود مرة واحدة بس وتشتغل مع أي نوع بيانات من غير تكرار.
            // 2- Type Safety (أمان الأنواع): ال Compiler بيكتشف أخطاء الأنواع وقت ال Compile Time بدل ما يحصل Run-time Error زي ما بيحصل مع object.
            // 3- Better Performance (أداء أحسن): بنمنع ال Boxing وال Unboxing اللي بتحصل مع ال Value Types لما نتعامل ب object.
            #endregion

            #region Question 2
            // Q2: Write a generic class Container<T> with Add and Get methods.

            Console.WriteLine("=== Question 2: Container<T> ===");
            Container<int> intContainer = new Container<int>();
            intContainer.Add(10);
            intContainer.Add(20);
            Console.WriteLine($"Int Container [0]: {intContainer.Get(0)}");

            Container<string> stringContainer = new Container<string>();
            stringContainer.Add("Clean Code");
            Console.WriteLine($"String Container [0]: {stringContainer.Get(0)}");
            Console.WriteLine();
            #endregion

            #region Question 3
            // Q3: What are multiple type parameters? Write Pair<TKey, TValue>.


            Console.WriteLine("=== Question 3: Pair<TKey, TValue> ===");
            Pair<int, string> pair1 = new Pair<int, string>(1, "One");
            Pair<string, bool> pair2 = new Pair<string, bool>("IsActive", true);
            Console.WriteLine($"Pair 1: {pair1}");
            Console.WriteLine($"Pair 2: {pair2}");
            Console.WriteLine();
            #endregion

            #region Question 4
            // Q4: What is a generic method? Write Swap<T> method.

            Console.WriteLine("=== Question 4: Swap<T> ===");
            int a = 5, b = 8;
            Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            Utility.Swap(ref a, ref b);
            Console.WriteLine($"After Swap : a = {a}, b = {b}");

            string first = "Ahmed", second = "Omar";
            Utility.Swap(ref first, ref second);
            Console.WriteLine($"After String Swap: first = {first}, second = {second}");
            Console.WriteLine();
            #endregion

            #region Question 5
            // Q5: Write a generic method FindMax<T> that finds maximum value.

            Console.WriteLine("=== Question 5: FindMax<T> ===");
            int[] numbers = { 10, 45, 7, 99, 23 };
            Console.WriteLine($"Max Number: {Utility.FindMax(numbers)}");

            Product[] products =
            {
                new Product(1, "Laptop", 5000),
                new Product(2, "Mouse", 100),
                new Product(3, "Keyboard", 500)
            };
            Console.WriteLine($"Max Product: {Utility.FindMax(products)}");
            Console.WriteLine();
            #endregion

            #region Question 6
            // Q6: What is a generic interface? Write IRepository<T>.

            Console.WriteLine("=== Question 6: IRepository<T> ===");
            IRepository<Product> productRepo = new ProductRepository();
            productRepo.Add(new Product(1, "Laptop", 5000));
            productRepo.Add(new Product(2, "Mouse", 200));
            Console.WriteLine($"Products Count: {productRepo.GetAll().Count}");
            Console.WriteLine($"Product By Id 2: {productRepo.GetById(2)}");
            productRepo.Delete(2);
            Console.WriteLine($"Products Count After Delete: {productRepo.GetAll().Count}");
            Console.WriteLine();
            #endregion

            #region Question 7
            // Q7: What is the 'struct' constraint? Write an example.

            Console.WriteLine("=== Question 7: struct Constraint ===");
            ValueContainer<int> intVal = new ValueContainer<int>(100);
            ValueContainer<double> doubleVal = new ValueContainer<double>(15.5);
            Console.WriteLine($"Int Value: {intVal.Value}, Double Value: {doubleVal.Value}");
            Console.WriteLine();
            #endregion

            #region Question 8
            // Q8: What is the 'class' constraint? Write an example.

            Console.WriteLine("=== Question 8: class Constraint ===");
            ReferenceContainer<string> strRef = new ReferenceContainer<string>("Hello Generics");
            ReferenceContainer<Product> prodRef = new ReferenceContainer<Product>(new Product(1, "Screen", 3000));
            Console.WriteLine($"String Ref: {strRef.Value}");
            Console.WriteLine($"Product Ref: {prodRef.Value}");
            Console.WriteLine();
            #endregion

            #region Question 9
            // Q9: What is the 'new()' constraint? Write an example.

            Console.WriteLine("=== Question 9: new() Constraint ===");
            Factory<Product> productFactory = new Factory<Product>();
            Product createdProduct = productFactory.Create();
            createdProduct.Id = 10;
            createdProduct.Name = "Headphones";
            createdProduct.Price = 800;
            Console.WriteLine($"Created By Factory: {createdProduct}");
            Console.WriteLine();
            #endregion

            #region Question 10
            // Q10: What is the interface constraint? Write an example.

            Console.WriteLine("=== Question 10: Interface Constraint ===");
            string[] names = { "Ali", "Ziad", "Mona" };
            Console.WriteLine($"Max Name (IComparable<string>): {Utility.FindMax(names)}");
            Console.WriteLine();
            #endregion

            #region Question 11
            // Q11: What is the base class constraint? Write an example.

            Console.WriteLine("=== Question 11: Base Class Constraint ===");
            AnimalShelter<Dog> dogShelter = new AnimalShelter<Dog>();
            dogShelter.Add(new Dog("Rex"));
            dogShelter.Add(new Dog("Max"));
            dogShelter.MakeAllSpeak();

            AnimalShelter<Cat> catShelter = new AnimalShelter<Cat>();
            catShelter.Add(new Cat("Mshmsh"));
            catShelter.MakeAllSpeak();
            Console.WriteLine();
            #endregion

            #region Question 12
            // Q12: How do you apply multiple constraints? Write an example.

            Console.WriteLine("=== Question 12: Multiple Constraints ===");
            EntityFactory<Product> entityFactory = new EntityFactory<Product>();
            Product p = entityFactory.Create();
            p.Id = 99;
            p.Name = "Tablet";
            p.Price = 4500;
            Console.WriteLine($"Entity Created: {p}");
            Console.WriteLine();
            #endregion

            #region Question 13
            // Q13: What does the 'default' keyword do in generics?

            // - كلمة default(T) بترجع القيمة الافتراضية المناسبة لنوع T لأننا مش عارفين وقت الكتابة هيبقى Value Type ولا Reference Type:
            //   * لل Value Types الرقمية: 0
            //   * لل bool: false
            //   * لل Reference Types: null

            Console.WriteLine("=== Question 13: default Keyword ===");
            Console.WriteLine($"default(int)    : {default(int)}");
            Console.WriteLine($"default(bool)   : {default(bool)}");
            string? defaultStr = default(string);
            Console.WriteLine($"default(string) : {(defaultStr is null ? "null" : defaultStr)}");
            Console.WriteLine();
            #endregion

            #region Question 14
            // Q14: Write a SafeList<T> that returns default when the index is invalid.

            Console.WriteLine("=== Question 14: SafeList<T> ===");
            SafeList<int> safeIntList = new SafeList<int>();
            safeIntList.Add(10);
            safeIntList.Add(20);
            Console.WriteLine($"Index 0 : {safeIntList.GetAt(0)}");
            Console.WriteLine($"Index 5 (invalid) : {safeIntList.GetAt(5)}");

            SafeList<string> safeStrList = new SafeList<string>();
            safeStrList.Add("C#");
            Console.WriteLine($"String Index 3 (invalid) : {(safeStrList.GetAt(3) is null ? "null" : safeStrList.GetAt(3))}");
            Console.WriteLine();
            #endregion

            #region Question 15
            // Q15: What is covariance? Explain the 'out' keyword.

            Console.WriteLine("=== Question 15: Covariance (out) ===");
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;
            Animal producedAnimal = animalProducer.Produce();
            Console.WriteLine($"Produced Animal: {producedAnimal.Name} ({producedAnimal.Speak()})");
            Console.WriteLine();
            #endregion

            #region Question 16
            // Q16: What is contravariance? Explain the 'in' keyword.

            Console.WriteLine("=== Question 16: Contravariance (in) ===");
            IConsumer<Animal> animalConsumer = new AnimalConsumer();
            IConsumer<Dog> dogConsumer = animalConsumer;
            dogConsumer.Consume(new Dog("Rex"));
            Console.WriteLine();
            #endregion

            #region Question 17
            // Q17: What is the difference between covariance and contravariance?

            // 1- الكلمة المفتاحية: ال Covariance بتستخدم out، أما ال Contravariance بتستخدم in.
            // 2- اتجاه التحويل:
            //    - Covariance (out): من Derived (Child) إلى Base (Parent) -> زي IProducer<Dog> إلى IProducer<Animal>.
            //    - Contravariance (in): من Base (Parent) إلى Derived (Child) -> زي IConsumer<Animal> إلى IConsumer<Dog>.
            // 3- مكان استخدام T:
            //    - Covariance (out): Return Type (مخرج / Producer) فقط.
            //    - Contravariance (in): Input Parameter (مدخل / Consumer) فقط.
            // 4- بدون out و in الوضع الافتراضي اسمه Invariance ومبيسمحش بالتحويل.
            #endregion

            #region Question 18
            // Q18: How do static members work in generic types?

            Console.WriteLine("=== Question 18: Static Members in Generic Types ===");
            Counter<int>.Increment();
            Counter<int>.Increment();
            Counter<int>.Increment();
            Counter<string>.Increment();
            Console.WriteLine($"Counter<int>.Count    : {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>.Count : {Counter<string>.Count}");
            Console.WriteLine();
            #endregion

            #region Question 19
            // Q19: How can you inherit from a generic class?

            Console.WriteLine("=== Question 19: Generic Inheritance ===");
            IntList intList = new IntList();
            intList.Add(10);
            intList.Add(20);
            intList.Add(30);
            Console.WriteLine($"IntList Count: {intList.Count}, Sum: {intList.Sum()}");

            CustomList<string> customList = new CustomList<string>();
            customList.Add("First");
            customList.Add("Second");
            customList.PrintAll();
            Console.WriteLine();
            #endregion

            #region Question 20
            // Q20: Complete Exercise - Create a generic Cache<TKey, TValue> with Add, Get, Remove, Contains, and expiration support.

            Console.WriteLine("=== Question 20: Generic Cache<TKey, TValue> ===");
            Cache<string, string> cache = new Cache<string, string>();

            cache.Add("user1", "Ahmed", 10);
            cache.Add("tempToken", "XYZ123", 1);

            Console.WriteLine($"Contains user1     : {cache.Contains("user1")}");
            Console.WriteLine($"Get user1          : {cache.Get("user1")}");
            Console.WriteLine($"Get tempToken      : {cache.Get("tempToken")}");

            Thread.Sleep(1100);
            Console.WriteLine($"Contains tempToken After Expiration : {cache.Contains("tempToken")}");
            Console.WriteLine($"Get tempToken After Expiration      : {(cache.Get("tempToken") is null ? "null (Expired)" : cache.Get("tempToken"))}");

            cache.Remove("user1");
            Console.WriteLine($"Contains user1 After Remove         : {cache.Contains("user1")}");
            #endregion
        }
    }
}
