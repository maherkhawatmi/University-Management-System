import sqlite3
import unittest
from pathlib import Path

class SchemaTests(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(':memory:')
        self.db.executescript((Path(__file__).resolve().parents[1]/'schema.sql').read_text())
        self.db.execute("INSERT INTO Students(Name,Age,Department) VALUES('Demo Student',22,'Engineering')")
        self.db.execute("INSERT INTO Courses(Title,Code,Credits) VALUES('Databases','CENG301',3)")
    def tearDown(self): self.db.close()
    def enroll(self):
        self.db.execute("INSERT INTO Registrations(StudentID,CourseID,Semester,Grade,RegistrationDate) VALUES(1,1,'2026 Fall',85,'2026-12-17')")
    def test_join_and_update(self):
        self.enroll()
        self.db.execute('UPDATE Registrations SET Grade=90 WHERE RegistrationID=1')
        self.assertEqual(self.db.execute('SELECT s.Name,c.Code,r.Grade FROM Registrations r JOIN Students s USING(StudentID) JOIN Courses c USING(CourseID)').fetchone(),('Demo Student','CENG301',90))
    def test_duplicate_enrollment(self):
        self.enroll()
        with self.assertRaises(sqlite3.IntegrityError): self.enroll()
    def test_foreign_key_and_delete(self):
        self.enroll()
        with self.assertRaises(sqlite3.IntegrityError): self.db.execute('DELETE FROM Students WHERE StudentID=1')
        self.db.execute('DELETE FROM Registrations WHERE RegistrationID=1')
        self.db.execute('DELETE FROM Students WHERE StudentID=1')
        self.assertEqual(self.db.execute('SELECT COUNT(*) FROM Students').fetchone()[0],0)
    def test_validation(self):
        with self.assertRaises(sqlite3.IntegrityError): self.db.execute("INSERT INTO Students(Name,Age,Department) VALUES('x',5,'x')")
        with self.assertRaises(sqlite3.IntegrityError): self.db.execute("INSERT INTO Courses(Title,Code,Credits) VALUES('Other','ceng301',3)")
        self.enroll()
        with self.assertRaises(sqlite3.IntegrityError): self.db.execute('UPDATE Registrations SET Grade=101')
    def test_nullable_grade_and_missing_student(self):
        self.db.execute("INSERT INTO Registrations(StudentID,CourseID,Semester,RegistrationDate) VALUES(1,1,'Spring','2026-12-17')")
        self.assertIsNone(self.db.execute('SELECT Grade FROM Registrations').fetchone()[0])
        with self.assertRaises(sqlite3.IntegrityError): self.db.execute("INSERT INTO Registrations(StudentID,CourseID,Semester,RegistrationDate) VALUES(999,1,'Spring','2026-12-17')")
    def test_initialize_preserves_records(self):
        self.db.executescript((Path(__file__).resolve().parents[1]/'schema.sql').read_text())
        self.assertEqual(self.db.execute('SELECT COUNT(*) FROM Students').fetchone()[0],1)
if __name__=='__main__': unittest.main()
