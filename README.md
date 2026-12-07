# Activity 1 - C# Console Application : Student Grade Evaluation System



**Name:** *Rumbaoa, Aliza Joie R.*

**Section:** *BSCS 3-2*

**Project Name:** *StudentGradeEvaluator*



\---------------------------------------------------------------------------------------





#### **How to Open and Run the Project:**



1. Extract the Zip File to a local folder.
2. Open Visual Studio and click "***Open a project or solution***".
3. Navigate to the extracted folder and open '***StudentGradeEvaluator.slnx***' (or '***StudentGradeEvaluator.csproj***').
4. Build and run the console application (Click on the green play button).





\---------------------------------------------------------------------------------------





**NOTE:** *After displaying a student's final grade, academic standing, and pass/fail status, the application prompts "Evaluate another student? (y/n):" inside a `while (true)` loop. Entering `y` or `yes` (in any casing) starts a new evaluation cycle immediately without restarting the program, while entering `n` or `no` breaks out of the loop and exits cleanly.*





\--------------------------------------------------------------------------------------- 



#### 

#### **Testing the Code:**



\---

##### **Test Case 1 - Evaluate a Student with valid grades.**



**Input:** 



&#x09;Student's Full Name: Juan Carlos

&#x20;

&#x09;Quiz Grade: 90



&#x09;Midterm Exam Grade: 95



&#x09;Final Exam Grade: 97





**Expected Output:**

&#x09;

&#x09;Student: Juan Carlos



&#x09;Final Grade: 94.30



&#x09;Academic Standing: Excellent



&#x09;Status: PASSED





**Actual Output:** 



&#x09;Student: Juan Carlos



&#x09;Final Grade: 94.30



&#x09;Academic Standing: Excellent



&#x09;Status: PASSED





\---

##### **Test Case 2 - Use grades that produce a final grade of exactly 75.00.**



**Input:**



&#x09;Student's Full Name: Janine Berdine



&#x09;Quiz Grade: 65



&#x09;Midterm Exam Grade: 85



&#x09;Final Exam Grade: 75





**Expected Output:**



&#x09;Student: Janine Berdine



&#x09;Final Grade: 75.00



&#x09;Academic Standing: Satisfactory



&#x09;Status: PASSED





**Actual Output:**



&#x09;Student: Janine Berdine



&#x09;Final Grade: 75.00



&#x09;Academic Standing: Satisfactory



&#x09;Status: PASSED





\---

##### **Test Case 3 - Enter an invalid grade such as abc or 101.**



**Input:**



&#x09;Student's Full Name: Lin Manuel Miranda



&#x09;Quiz Grade: 90



&#x09;Midterm Exam Grade: *INCORRECT Input sample used - 123* || **CORRECT Input sample used - 89**



&#x09;Final Exam Grade: *INCORRECT Input sample used - 321* || **CORRECT Input sample used - 90**





**Expected Output:**



&#x09;Student: Lin Manuel Miranda



&#x09;Final Grade: Should state "*Invalid grade. Enter a number from 0-100.*" until inputs are within condition (numbers from 0-100). || **Output sample from CORRECT input samples: 89.70**



&#x09;Academic Standing: *Depends on inputted grades* (**in this sample output case: Very Good**)



&#x09;Status: Depends on Academic Standing (**in this sample output case: PASSED**)





**Actual Output:**



&#x09;Student: Lin Manuel Miranda



&#x09;Final Grade: 89.70



&#x09;Academic Standing: Very Good



&#x09;Status: PASSED





**---**



