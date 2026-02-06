using task1;

Student student1 = new Student("Firdavs", 25, 98.5);
Student student2 = new Student("Rasul", 22, 93.5);
Student student3 = new Student("Jonon", 21, 99.5);
Student student4 = new Student("Latif", 35, 100);

StudentManager manager1 = new StudentManager("Mustafo");
manager1.AddStudent(student1);
manager1.AddStudent(student2);
manager1.AddStudent(student3);
manager1.AddStudent(student4);

manager1.FindStudent("Firdavs");
manager1.RemoveStudent(student2);
