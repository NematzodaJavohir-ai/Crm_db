using System.Text;
using Domain.Entities;
using Infrastructure.Services;
var studentService = new StudentService();
var groupService = new GroupService();
var mentorsservice = new MentorService();
var studentsgroupservice = new StudentGroupService();
var statisticservice = new StatisticsService();
var courseService = new CourseService();
Console.OutputEncoding = Encoding.UTF8;


while (true)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔═══════════════════════════════════════════════════╗");
    Console.WriteLine("║               🚀  CRM - DASHBOARD                 ║");
    Console.WriteLine("╚═══════════════════════════════════════════════════╝");
    Console.ResetColor();

    Console.WriteLine(" 1. 🎓 Управление Студентами");
    Console.WriteLine(" 2. 📚 Управление Курсами");
    Console.WriteLine(" 3. 👥 Управление Группами");
    Console.WriteLine(" 4. 👨‍🏫 Управление Менторами");
    Console.WriteLine(" 5. 📊 Аналитические Отчеты");
    Console.WriteLine(" 0. 🚪 Выход из CRM");

    Console.Write("\nВыберите раздел: ");
    string mainChoice = Console.ReadLine();

    switch (mainChoice)
    {
        case "1": StudentMenu(); break;
        case "2": CourseMenu(); break;
        case "3": GroupMenu(); break;
        case "4": MentorMenu(); break;
        case "5": StatisticsMenu(); break;
        case "0": return;
        default:
            Console.WriteLine("❌ Ошибка: Выберите пункт от 0 до 5.");
            Thread.Sleep(1000);
            break;
    }
}
//Studentttttttttttttttttttttttt
void StudentMenu()
{
    while (true)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║      👤  УПРАВЛЕНИЕ СТУДЕНТАМИ        ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.ResetColor();
        
        Console.WriteLine(" 1. 📋 Весь список");
        Console.WriteLine(" 2. ➕ Добавить студента");
        Console.WriteLine(" 3. 🔍 Найти по ID");
        Console.WriteLine(" 4. 🔄 Обновить данные");
        Console.WriteLine(" 5. ❌ Удалить студента");
        Console.WriteLine(" 0. 🔙 Назад в главное меню");

        Console.Write("\nВведите действие: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": ShowAllStudents(); break;
            case "2": AddStudent(); break;
            case "3": ShowStudentById(); break;
            case "4": UpdateStudent(); break;
            case "5": RemoveStudent(); break; 
            case "0": return; 
            default:
                Console.WriteLine("⚠️ Неверный ввод, попробуй еще раз.");
                Thread.Sleep(800);
                break;
        }
    }
}
void AddStudent()
{
    Console.WriteLine("\n✨ Регистрация нового студента ✨");
    Console.Write("📝 ФИО: ");
    string name = Console.ReadLine();
    Console.Write("📧 Email: ");
    string email = Console.ReadLine();
    Console.Write("📞 Телефон: ");
    string phone = Console.ReadLine();

    var student = new Student
    {
        Fullname = name, 
        Email = email,
        Phone = phone,
        EnrollmentDate = DateTime.Now
    };

    studentService.CreateStudent(student);
    Console.WriteLine("✅ Готово! Нажми любую клавишу...");
    Console.ReadKey();
}

void ShowAllStudents()
{
    Console.Clear();
    Console.WriteLine("📂 ====== СПИСОК ВСЕХ СТУДЕНТОВ ======");
    var list = studentService.GetStudents();
    
    foreach (var s in list)
    {
        Console.WriteLine($"🆔 ID: {s.StudentId} | 👤 {s.Fullname}");
        Console.WriteLine($"📧 {s.Email} | 📞 {s.Phone}");
        Console.WriteLine("--------------------------------------");
    }
    Console.WriteLine("\nНажми любую клавишу для возврата...");
    Console.ReadKey();
}

void ShowStudentById()
{
    Console.Write("🔍 Введите ID студента: ");
    if(int.TryParse(Console.ReadLine(), out int id))
    {
        var s = studentService.GetStudentById(id);
        if (s != null)
        {
            Console.WriteLine($"\n✅ Найден: {s.Fullname} | Email: {s.Email}");
        }
        else Console.WriteLine("❌ Студент не найден.");
    }
    Console.ReadKey();
}

void UpdateStudent()
{
    Console.Write("⚙️ Введите ID для редактирования: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var s = studentService.GetStudentById(id);
        if (s != null)
        {
            Console.Write($"Новое имя ({s.Fullname}): ");
            string newName = Console.ReadLine();
            s.Fullname = string.IsNullOrEmpty(newName) ? s.Fullname : newName;
            studentService.UpdateStudent(s);
            Console.WriteLine("✅ Данные обновлены!");
        }
        else Console.WriteLine("❌ Не найден.");
    }
    Console.ReadKey();
}

void RemoveStudent()
{
    Console.Write("🗑️ Введите ID для удаления: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        studentService.DeleteStudent(id);
        Console.WriteLine("🚀 Операция завершена.");
    }
    Console.ReadKey();
}
//Courseeeeeeeeeeeeeeee
void CourseMenu()
{
    while (true)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║         📚 УПРАВЛЕНИЕ КУРСАМИ          ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine(" 1. 📜 Список всех курсов");
        Console.WriteLine(" 2. ➕ Добавить новый курс");
        Console.WriteLine(" 3. 🔍 Найти по ID");
        Console.WriteLine(" 4. 🔄 Обновить курс");
        Console.WriteLine(" 5. 🗑️  Удалить курс");
        Console.WriteLine(" 0. 🔙 Назад");

        Console.Write("\nВаш выбор: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": ShowAllCourses(); break;
            case "2": AddCourse(); break;
            case "3": ShowCourseById(); break;
            case "4": UpdateCourse(); break;
            case "5": RemoveCourse(); break;
            case "0": return;
            default:
                Console.WriteLine("⚠️ Неверный ввод!");
                Thread.Sleep(800);
                break;
        }
    }
}
void AddCourse()
{
    Console.WriteLine("\n✨ Регистрация нового курса ✨");
    Console.Write("📘 Название: ");
    string title = Console.ReadLine();
    Console.Write("📝 Описание: ");
    string desc = Console.ReadLine();
    Console.Write("⏱️ Длительность (недели): ");
    int.TryParse(Console.ReadLine(), out int duration);

    var course = new Course
    {
        Title = title,
        Description = desc,
        DurationWeeks = duration
    };

    courseService.CreateCourse(course);
    Console.WriteLine("✅ Курс добавлен! Нажми клавишу...");
    Console.ReadKey();
}

void ShowAllCourses()
{
    Console.Clear();
    Console.WriteLine("📂 ====== СПИСОК КУРСОВ CRM ======");
    var list = courseService.GetCourses();
    foreach (var c in list)
    {
        Console.WriteLine($"🆔 ID: {c.CourseId} | 📘 {c.Title}");
        Console.WriteLine($"⏱️ {c.DurationWeeks} нед. | 📝 {c.Description}");
        Console.WriteLine("----------------------------------");
    }
    Console.ReadKey();
}
void ShowCourseById()
{
    Console.Clear();
    Console.WriteLine("🔍 [ПОИСК КУРСА ПО ID]");
    Console.Write("\nВведите ID курса: ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var c = courseService.GetCourseById(id);
        
        if (c != null)
        {
            Console.WriteLine("\n✅ КУРС НАЙДЕН:");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"🆔 ID курса:    {c.CourseId}");
            Console.WriteLine($"📘 Название:    {c.Title}");
            Console.WriteLine($"⏱️ Длительность: {c.DurationWeeks} недель");
            Console.WriteLine($"📝 Описание:    {c.Description ?? "Описание отсутствует"}");
            Console.WriteLine("--------------------------------------");
        }
        else
        {
            Console.WriteLine($"\n❌ Курс с ID {id} не найден.");
        }
    }
    else
    {
        Console.WriteLine("\n⚠️ Ошибка: Введите числовой ID.");
    }
    Console.WriteLine("\nНажми любую клавишу...");
    Console.ReadKey();
}

void UpdateCourse()
{
    Console.Write("⚙️ ID для редактирования: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var c = courseService.GetCourseById(id);
        if (c != null)
        {
            Console.Write($"Новый заголовок ({c.Title}): ");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrEmpty(newTitle)) c.Title = newTitle;

            Console.Write($"Новая длительность ({c.DurationWeeks}): ");
            if (int.TryParse(Console.ReadLine(), out int newDur)) c.DurationWeeks = newDur;

            courseService.UpdateCourse(c);
            Console.WriteLine("✅ Обновлено!");
        }
    }
    Console.ReadKey();
}

void RemoveCourse()

{
    Console.Write("🗑️ ID для удаления: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        courseService.DeleteCourse(id);
        Console.WriteLine("🚀 Удалено.");
    }
    Console.ReadKey();
}

//Grouuuuuuuuuuuuuuuuuuup

void GroupMenu()
{
    while (true)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║        👥  УПРАВЛЕНИЕ ГРУППАМИ         ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine(" 1. 📋 Список всех групп");
        Console.WriteLine(" 2. ➕ Создать новую группу");
        Console.WriteLine(" 3. 🔍 Найти группу по ID");
        Console.WriteLine(" 4. 🔄 Обновить данные группы");
        Console.WriteLine(" 5. 🗑️  Удалить группу");
        Console.WriteLine(" 0. 🔙 Назад в главное меню");

        Console.Write("\nВведите действие: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": ShowAllGroups(); break;
            case "2": AddGroup(); break;
            case "3": ShowGroupById(); break;
            case "4": UpdateGroup(); break;
            case "5": RemoveGroup(); break;
            case "0": return;
            default:
                Console.WriteLine("⚠️ Ошибка ввода!");
                Thread.Sleep(800);
                break;
        }
    }
}


void AddGroup()
{
    Console.Clear();
    Console.WriteLine("✨ [ОТКРЫТИЕ НОВОЙ ГРУППЫ]");
    
    Console.Write("🛡️ Название группы: ");
    string name = Console.ReadLine();
    
    Console.Write("📚 ID Курса: ");
    int.TryParse(Console.ReadLine(), out int cId);
    
    Console.Write("👨‍🏫 ID Ментора: ");
    int.TryParse(Console.ReadLine(), out int mId);

    var group = new Group 
    {
        GroupName = name,
        CourseId = cId,
        MentorId = mId,
        StartDate = DateTime.Now
    };

    groupService.CreateGroup(group); 
    Console.WriteLine("\n✅ Группа успешно создана и сохранена в базу!");
    Console.ReadKey();
}

void UpdateGroup()
{
    Console.Clear();
    Console.Write("⚙️ Введите ID группы для редактирования: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        Group? g = groupService.GetGroupById(id);
        
        if (g != null)
        {
            Console.WriteLine($"\n📝 Редактируем: {g.GroupName}");
            Console.WriteLine("----------------------------------");
            
            Console.Write($"Новое название ({g.GroupName}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrEmpty(newName)) g.GroupName = newName;
            
            Console.Write($"Новый ID курса ({g.CourseId}): ");
            if (int.TryParse(Console.ReadLine(), out int newCId)) g.CourseId = newCId;
            
            Console.Write($"Новый ID ментора ({g.MentorId}): ");
            if (int.TryParse(Console.ReadLine(), out int newMId)) g.MentorId = newMId;
            
            groupService.UpdateGroup(g);
            Console.WriteLine("\n✅ Данные группы успешно обновлены!");
        }
        else 
        {
            Console.WriteLine("❌ Группа не найдена.");
        }
    } 
    
    Console.WriteLine("\nНажми любую клавишу для возврата...");
    Console.ReadKey();
}

void ShowAllGroups()
{
    Console.Clear();
    Console.WriteLine("📂 ====== СПИСОК ГРУПП CRM ======");
    var list = groupService.GetGroups();
    
    if (list.Count == 0) Console.WriteLine("Список пока пуст.");

    foreach (var g in list)
    {
        Console.WriteLine($"🆔 ID: {g.GroupId} | 🛡️ Группа: {g.GroupName}");
        Console.WriteLine($"📚 Курс: {g.CourseId} | 👨‍🏫 Ментор: {g.MentorId}");
        Console.WriteLine("----------------------------------");
    }
    Console.ReadKey();
}

void ShowGroupById()
{
    Console.Clear();
    Console.Write("🔍 Введите ID группы: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var g = groupService.GetGroupById(id);
        if (g != null)
        {
            Console.WriteLine("\n✅ ГРУППА НАЙДЕНА:");
            Console.WriteLine("══════════════════════════════════");
            Console.WriteLine($"🆔 ID группы:   {g.GroupId}");
            Console.WriteLine($"🛡️ Название:    {g.GroupName}");
            Console.WriteLine($"📚 ID Курса:    {g.CourseId}");
            Console.WriteLine($"👨‍🏫 ID Ментора:  {g.MentorId}");
            Console.WriteLine($"📅 Дата начала: {g.StartDate:dd.MM.yyyy}");
            Console.WriteLine("══════════════════════════════════");
        }
        else Console.WriteLine("❌ Группа не найдена.");
    }
    Console.ReadKey();
}

void RemoveGroup()
{
    Console.Clear();
    Console.Write("🗑️ Введите ID группы для удаления: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        groupService.DeleteGroup(id);
    }
    Console.ReadKey();
}

//Mentorsssssssssssss
void MentorMenu()

{
    while (true)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║        👨‍🏫  УПРАВЛЕНИЕ МЕНТОРАМИ        ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine(" 1. 📜 Список всех менторов");
        Console.WriteLine(" 2. ➕ Добавить нового ментора");
        Console.WriteLine(" 3. 🔍 Поиск ментора по ID");
        Console.WriteLine(" 4. 🔄 Обновить данные ментора");
        Console.WriteLine(" 5. 🗑️  Удалить ментора");
        Console.WriteLine(" 0. 🔙 Назад в главное меню");

        Console.Write("\nВыберите действие: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": ShowAllMentors(); break;
            case "2": AddMentor(); break;
            case "3": ShowMentorById(); break;
            case "4": UpdateMentor(); break;
            case "5": RemoveMentor(); break;
            case "0": return;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠️ Неверный ввод, попробуй еще раз!");
                Console.ResetColor();
                Thread.Sleep(1000);
                break;
        }
    }
}
void AddMentor()
{
    Console.Clear();
    Console.WriteLine("✨ [ДОБАВЛЕНИЕ НОВОГО МЕНТОРА]");
    
    Console.Write("👤 ФИО: ");
    string name = Console.ReadLine();
    
    Console.Write("📧 Email: ");
    string email = Console.ReadLine();
    
    Console.Write("📞 Телефон: ");
    string phone = Console.ReadLine();

    var mentor = new Mentor 
    {
        Fullname = name,
        Email = email,
        Phone = phone
    };

    mentorsservice.CreateMentor(mentor);
    Console.WriteLine("\n✅ Наставник успешно зарегистрирован!");
    Console.ReadKey();
}

void ShowAllMentors()
{
    Console.Clear();
    Console.WriteLine("📂 ====== СПИСОК МЕНТОРОВ CRM ======");
    var list = mentorsservice.GetMentors();

    if (list.Count == 0) Console.WriteLine("В базе пока нет менторов.");

    foreach (var m in list)
    {
        Console.WriteLine($"🆔 ID: {m.MentorId} | 👨‍🏫 {m.Fullname}");
        Console.WriteLine($"📧 {m.Email} | 📞 {m.Phone}");
        Console.WriteLine("----------------------------------");
    }
    Console.ReadKey();
}

void ShowMentorById()
{
    Console.Clear();
    Console.Write("🔍 Введите ID ментора: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var m = mentorsservice.GetMentorById(id);
        if (m != null)
        {
            Console.WriteLine("\n✅ КАРТОЧКА МЕНТОРА:");
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine($"🆔 ID:      {m.MentorId}");
            Console.WriteLine($"👤 ФИО:     {m.Fullname}");
            Console.WriteLine($"📧 Email:   {m.Email}");
            Console.WriteLine($"📞 Телефон: {m.Phone}");
            Console.WriteLine("════════════════════════════════════════");
        }
        else Console.WriteLine("❌ Ментор не найден.");
    }
    Console.ReadKey();
}

void UpdateMentor()
{
    Console.Clear();
    Console.Write("⚙️ ID ментора для редактирования: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var m = mentorsservice.GetMentorById(id);
        if (m != null)
        {
            Console.WriteLine($"\n📝 Редактируем: {m.Fullname}");
            
            Console.Write($"Новое ФИО ({m.Fullname}): ");
            string name = Console.ReadLine();
            if (!string.IsNullOrEmpty(name)) m.Fullname = name;

            Console.Write($"Новый Email ({m.Email}): ");
            string email = Console.ReadLine();
            if (!string.IsNullOrEmpty(email)) m.Email = email;

            Console.Write($"Новый Телефон ({m.Phone}): ");
            string phone = Console.ReadLine();
            if (!string.IsNullOrEmpty(phone)) m.Phone = phone;

            mentorsservice.UpdateMentor(m);
            Console.WriteLine("\n✅ Данные обновлены!");
        }
        else Console.WriteLine("❌ Не найден.");
    }
    Console.ReadKey();
}

void RemoveMentor()
{
    Console.Clear();
    Console.Write("🗑️ Введите ID ментора для удаления: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        mentorsservice.DeleteMentor(id);
    }
    Console.ReadKey();
}
//Analysticccccc
void StatisticsMenu()
{
    while (true)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║        📈 АНАЛИТИКА И ОТЧЕТЫ           ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine(" 1. 📊 Общая статистика (Счетчики)");
        Console.WriteLine(" 2. 🎓 Отчеты по Студентам (Группы/Статус)");
        Console.WriteLine(" 3. 👥 Отчеты по Группам (Наполняемость)");
        Console.WriteLine(" 4. 📚 Аналитика Курсов (Популярность)");
        Console.WriteLine(" 5. 👨‍🏫 Аналитика Менторов (Нагрузка)");
        Console.WriteLine(" 0. 🔙 Назад");

        Console.Write("\nДействие: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": ShowGeneralStats(); break;
            case "2": ShowStudentAnalytics(); break;
            case "3": ShowGroupAnalytics(); break;
            case "4": ShowCourseAnalytics(); break;
            case "5": ShowMentorAnalytics(); break;
            case "0": return;
        }
    }
}
void ShowGeneralStats()
{
    Console.Clear();
    Console.WriteLine("=== 📊 ОБЩИЕ ПОКАЗАТЕЛИ CRM ===");
    Console.WriteLine($"Всего студентов: {statisticservice.GetTotalStudentsCount()}");
    Console.WriteLine($"Всего групп:     {statisticservice.GetTotalGroupsCount()}");
    Console.WriteLine($"Всего курсов:    {statisticservice.GetTotalCoursesCount()}");
    Console.WriteLine($"Всего менторов:  {statisticservice.GetTotalMentorsCount()}");

    double rate = statisticservice.GetCompletionRate();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"🎓 Процент завершения: {rate:F1}%");
    Console.ResetColor();

    Console.WriteLine("\n📅 Даты начала занятий:");
    var dates = statisticservice.GetAllStartDates();
    if (dates.Count > 0)
    {
        foreach(var d in dates) 
        {
            Console.WriteLine($"- {d:dd.MM.yyyy}");
        }
    }
    else 
    {
        Console.WriteLine("Даты пока не назначены.");
    }

    Console.WriteLine("\n[Нажми любую клавишу, чтобы вернуться в меню]");
    Console.ReadKey();
}
void ShowStudentAnalytics()
{
    Console.Clear();
    Console.WriteLine("=== СТУДЕНЧЕСКИЕ ОТЧЕТЫ ===");
    
    Console.WriteLine("\n❌ Студенты без групп:");
    var noGroup = studentService.GetStudentsWithoutGroups();
    noGroup.ForEach(s => Console.WriteLine($"- {s.Fullname}"));

    Console.WriteLine("\n📕 Отчисленные:");
    var dropped = studentService.GetDroppedOutStudents();
    dropped.ForEach(s => Console.WriteLine($"- {s.Fullname}"));

    Console.WriteLine("\n🎓 Выпускники:");
    var graduated = studentService.GetGraduatedStudents();
    graduated.ForEach(s => Console.WriteLine($"- {s.Fullname}"));

    Console.ReadKey();
}
void ShowGroupAnalytics()
{
    Console.Clear();
    Console.WriteLine("=== ЗАГРУЗКА ГРУПП ===");
    var counts = groupService.GetStudentsPerGroup();
    foreach(var item in counts) Console.WriteLine($"Группа {item.GroupName}: {item.Count} чел.");
    
    Console.WriteLine("\n🚫 Пустые группы:");
    var empty = groupService.GetEmptyGroups();
    empty.ForEach(g => Console.WriteLine($"- {g.GroupName}"));
    Console.ReadKey();
}

void ShowCourseAnalytics()
{
    Console.Clear();
    Console.WriteLine("=== РЕЙТИНГ КУРСОВ ===");
    var mostPop = courseService.GetMostPopularCourse();
    Console.WriteLine($"🔥 Самый популярный: {mostPop?.Title}");

    Console.WriteLine("\n🏆 ТОП-3 курса:");
    courseService.GetTopThreeCourses().ForEach(c => Console.WriteLine($"- {c.Title}"));

    Console.WriteLine("\n📉 Непопулярные (последние 3):");
    courseService.GetLeastPopularCourses().ForEach(c => Console.WriteLine($"- {c.Title}"));
    Console.ReadKey();
}
void ShowMentorAnalytics()
{
    Console.Clear();
    Console.WriteLine("=== ЭФФЕКТИВНОСТЬ МЕНТОРОВ ===");
    var topMentor = mentorsservice.GetMentorWithMostStudents();
    Console.WriteLine($"🌟 Лидер по студентам: {topMentor?.Fullname}");

    Console.WriteLine("\n📚 Менторы на нескольких курсах:");
    var busy = mentorsservice.GetMentorsWithMultipleCourses();
    busy.ForEach(m => Console.WriteLine($"- {m.Fullname}"));
    Console.ReadKey();
}