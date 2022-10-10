USE TimeSheetDB;

/*

Attention 
TRUNCATE TABLE ProjectTimeEntry;
TRUNCATE TABLE Employee;
TRUNCATE TABLE Project;
*/

INSERT INTO Employee(employeeId, firstName, lastName, address, gender, login, password, role)
VALUES
	(99, 'Sauron', 'Le Maya', '123, rue du Mordor', 'M', 'emp-99', SHA1('pwd-999'), 'Manager'),
	(100, 'Harry', 'Potter', '123, rue de Poudlard', 'M', 'emp-100', SHA1('pwd-100'), 'Employee'), 
	(101, 'Sherlock', 'Holmes', '221B, Baker street', 'M', 'emp-101', SHA1('pwd-101'), 'Employee'),
	(102, 'John', 'Watson', '221B, Baker street', 'M', 'emp-102', SHA1('pwd-102'), 'Employee'),
	(103, 'James', 'Moriarty', '212 rue X', 'M', 'emp-103', SHA1('pwd-103'), 'Employee'), 
	(802, 'Emmeline', 'Pankhurst', '234, rue Gauchetière', 'F', 'emp-802', SHA1('pwd-802'), 'Employee'), 
	(990, 'Rosalind', 'Franklin', '234, rue Gauchetière', 'F', 'emp-990', SHA1('pwd-990'), 'Employee'),
	(991, 'Simone', 'de Beauvoir', '234, rue Gauchetière', 'F', 'emp-991', SHA1('pwd-991'), 'Employee'),
	(992, 'Simone', 'Veil', '234, rue Gauchetière', 'F', 'emp-992', SHA1('pwd-992'), 'Employee'),
	(994, 'Wangari', 'Maathai', '234, rue Gauchetière', 'F', 'emp-994', SHA1('pwd-994'), 'Employee'),
	(1000, 'Gandalf', 'Le girs', 'Valinor', 'M', 'emp-1000', SHA1('pwd-1000'), 'Employee'), 
	(1001, 'Saroumane', 'Le blanc', 'Valinor', 'M' ,'emp-1001', SHA1('pwd-1001'), 'Employee'),
	(1002, 'Radagast', 'Le brun', 'Valinor','M','emp-1002', SHA1('pwd-1002'), 'Employee'),
	(2001, 'Marie', 'Curie', '234, rue Gauchetière', 'F', 'emp-2001', SHA1('pwd-2001'), 'Employee');



INSERT INTO Project(projectId, projectName, projectDescription)
VALUES	(600, 'Big Husky', 'Lorem ipsum dolor sit amet, consectetur adipiscing elit.'), 
	(400, 'Austris', 'Sapinus Maximus.'), 
	(500, 'Breeze', 'morbide puéril marelle bigmouth bouledogue abandonné certains destin financer cosmétique.'),
	(950, 'Phoenix2', 'Suspendisse euismod hendrerit pretium.'),
	(990, 'Mecha', 'effacer interdit champignon chimique la passion malédiction vibreur anomalie orthodoxe hickory.'),


	(600, 'Big Husky', 'Lorem ipsum dolor sit amet, consectetur adipiscing elit.'), 
	(700, 'Apollo', 'Proin pellentesque ultricies suscipit. Integer id porta metus.'), 
	(800, 'Astro', 'Integer pulvinar felis ac viverra malesuada.'),
	(801, 'Barcelona', 'Ut libero metus, lacinia quis turpis sit amet, bibendum ullamcorper velit.'),
	(900, 'Phoenix', 'Suspendisse euismod hendrerit pretium.'), 
	(995, 'Congé parental', 'L’employée qui vient d’accouché a droit à une semaine de congé parental, excluant la fin de semaine'),
	(996, 'Transport en voiture', 'La moitié de ce temps est comptée comme du temps au bureau, pour un maximum de 1/2 heure par jour.'), 
	(997, 'Transport en commun', 'Ce temps est compté comme du temps au bureau, pour un maximum de 1 heure par jour.'),
	(998, 'Congé férié', 'Les 420 minutes sont considérées comme du temps de présence au bureau. Il est permis de faire du télétravail en plus durant la journée.'),
	(999, 'Congé de maladie', 'Les 420 minutes sont considérées comme du temps de présence au bureau. Il n’est pas permis d’utiliser les congés de maladie la fin de semaine'),
	(1000, 'FreshMove', 'Sed sagittis purus at magna consectetur efficitur.'), 
	(1001, 'Steamy Ray', 'Phasellus sit amet ipsum blandit, malesuada ex aliquet, blandit nulla.'), 
	(1002, 'Aurora', 'Etiam aliquet ipsum vitae sollicitudin elementum.'), 
	(1003, 'Firecracker', 'Praesent sit amet enim turpis.');


INSERT INTO ProjectTimeEntry(employeeId, projectId, startDate, endDate, projectEntryDate, duration)
VALUES 
	(802, 999, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('03-10-2022', '%d-%m-%Y'), 420),
	(802, 400, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('03-10-2022', '%d-%m-%Y'), 450),
	(802, 400, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('04-10-2022', '%d-%m-%Y'), 450),
	(802, 400, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('05-10-2022', '%d-%m-%Y'), 450),
	(802, 500, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('06-10-2022', '%d-%m-%Y'), 435),
	(802, 500, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('07-10-2022', '%d-%m-%Y'), 500),
	(802, 950, STR_TO_DATE('03-10-2022', '%d-%m-%Y'), STR_TO_DATE('09-10-2022', '%d-%m-%Y'), STR_TO_DATE('08-10-2022', '%d-%m-%Y'), 400),
	(990, 400, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('05-09-2022', '%d-%m-%Y'), 50),
	(990, 500, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('05-09-2022', '%d-%m-%Y'), 250),
	(990, 990, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('05-09-2022', '%d-%m-%Y'), 400),
	(990, 400, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('06-09-2022', '%d-%m-%Y'), 400),
	(990, 400, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('07-09-2022', '%d-%m-%Y'), 400),
	(990, 500, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('05-09-2022', '%d-%m-%Y'), 400),
	(990, 500, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('09-09-2022', '%d-%m-%Y'), 400),
	(990, 950, STR_TO_DATE('05-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), STR_TO_DATE('11-09-2022', '%d-%m-%Y'), 30),
	(991, 400, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('19-09-2022', '%d-%m-%Y'), 250),
	(991, 500, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('19-09-2022', '%d-%m-%Y'), 300),
	(991, 990, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('19-09-2022', '%d-%m-%Y'), 400),
	(991, 400, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('20-09-2022', '%d-%m-%Y'), 520),
	(991, 996, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('21-09-2022', '%d-%m-%Y'), 400),
	(991, 400, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('21-09-2022', '%d-%m-%Y'), 500),
	(991, 997, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('22-09-2022', '%d-%m-%Y'), 300),
	(991, 500, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('22-09-2022', '%d-%m-%Y'), 550),	
	(991, 500, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('23-09-2022', '%d-%m-%Y'), 550),
	(991, 950, STR_TO_DATE('19-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), STR_TO_DATE('25-09-2022', '%d-%m-%Y'), 30),
	(992, 400, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-09-2022', '%d-%m-%Y'), 233),
	(992, 500, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-09-2022', '%d-%m-%Y'), 200),
	(992, 990, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-09-2022', '%d-%m-%Y'), 400),
	(992, 400, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('27-09-2022', '%d-%m-%Y'), 435),
	(992, 400, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('28-09-2022', '%d-%m-%Y'), 435),
	(992, 500, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('29-09-2022', '%d-%m-%Y'), 435),
	(992, 500, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-09-2022', '%d-%m-%Y'), 435),
	(992, 995, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('01-10-2022', '%d-%m-%Y'), 800),
	(992, 950, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), 400),
	(994, 400, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-09-2022', '%d-%m-%Y'), 280),
	(994, 500, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-09-2022', '%d-%m-%Y'), 450),
	(994, 990, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-09-2022', '%d-%m-%Y'), 100),
	(994, 400, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('27-09-2022', '%d-%m-%Y'), 450),
	(994, 400, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('28-09-2022', '%d-%m-%Y'), 55),
	(994, 500, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('29-09-2022', '%d-%m-%Y'), 435),
	(994, 500, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-09-2022', '%d-%m-%Y'), 500),
	(994, 950, STR_TO_DATE('26-09-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), STR_TO_DATE('02-10-2022', '%d-%m-%Y'), 400),
	(1001, 400, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('10-10-2022', '%d-%m-%Y'), 250),
	(1001, 500, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('10-10-2022', '%d-%m-%Y'), 300),
	(1001, 990, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('10-10-2022', '%d-%m-%Y'), 400),
	(1001, 400, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('11-10-2022', '%d-%m-%Y'), 520),
	(1001, 400, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('12-10-2022', '%d-%m-%Y'), 550),
	(1001, 500, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('13-10-2022', '%d-%m-%Y'), 550),
	(1001, 500, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('14-10-2022', '%d-%m-%Y'), 550),
	(1001, 950, STR_TO_DATE('10-10-2022', '%d-%m-%Y'), STR_TO_DATE('16-10-2022', '%d-%m-%Y'), STR_TO_DATE('15-10-2022', '%d-%m-%Y'), 30),
	(2001, 400, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('24-10-2022', '%d-%m-%Y'), 260),
	(2001, 500, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('24-10-2022', '%d-%m-%Y'), 200),
	(2001, 990, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('24-10-2022', '%d-%m-%Y'), 400),
	(2001, 400, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('25-10-2022', '%d-%m-%Y'), 460),
	(2001, 400, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('26-10-2022', '%d-%m-%Y'), 460),
	(2001, 500, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('27-10-2022', '%d-%m-%Y'), 460),
	(2001, 500, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('28-10-2022', '%d-%m-%Y'), 460),
	(2001, 950, STR_TO_DATE('24-10-2022', '%d-%m-%Y'), STR_TO_DATE('30-10-2022', '%d-%m-%Y'), STR_TO_DATE('29-10-2022', '%d-%m-%Y'), 1000),
	(100, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('12-09-2022', '%d-%m-%Y'), 420),
	(100, 700, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('12-09-2022', '%d-%m-%Y'), 120),
	(1000, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('12-09-2022', '%d-%m-%Y'), 420),
	(1000, 700, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('12-09-2022', '%d-%m-%Y'), 120),
	(1000, 700, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('13-09-2022', '%d-%m-%Y'), 420),
	(100, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('13-09-2022', '%d-%m-%Y'), 420),
	(1000, 700, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('14-09-2022', '%d-%m-%Y'), 420),
	(100, 700, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('14-09-2022', '%d-%m-%Y'), 420),
	(100, 900, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('15-09-2022', '%d-%m-%Y'), 420),
	(1000, 900, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('15-09-2022', '%d-%m-%Y'), 420),
	(1000, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('16-09-2022', '%d-%m-%Y'), 420),
	(100, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('16-09-2022', '%d-%m-%Y'), 420),
	(100, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('17-09-2022', '%d-%m-%Y'), 420),
	(1000, 600, STR_TO_DATE('12-09-2022', '%d-%m-%Y'), STR_TO_DATE('18-09-2022', '%d-%m-%Y'), STR_TO_DATE('17-09-2022', '%d-%m-%Y'), 420);