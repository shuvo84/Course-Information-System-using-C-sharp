-- phpMyAdmin SQL Dump
-- version 4.8.5
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jan 22, 2020 at 01:29 PM
-- Server version: 10.1.38-MariaDB
-- PHP Version: 7.1.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET AUTOCOMMIT = 0;
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `semester_info`
--

-- --------------------------------------------------------

--
-- Table structure for table `eight_details`
--

CREATE TABLE `eight_details` (
  `Subject Name` varchar(255) NOT NULL,
  `Subject Code` varchar(12) NOT NULL,
  `Credit` decimal(11,2) NOT NULL,
  `Teachers Name` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `eight_details`
--

INSERT INTO `eight_details` (`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES
('Cryptography and Network Security', 'CSE4231', '3.00', 'Md. Moshiur Rahman'),
('Compiler Design', 'CSE4232', '3.00', 'Shah Md. Tanvir Siddiquee'),
('Compiler Design Lab', 'CSE42P3', '0.75', 'Shah Md. Tanvir Siddiquee'),
('Mobile Application Development', 'CSE4234', '3.00', 'Md. Moshiur Rahman'),
('Mobile Application Development Lab', 'CSE42P5', '1.50', 'Md. Moshiur Rahman'),
('Project/Thesis', 'CSE4246', '4.00', 'A.S.M Mahmudul Hasan'),
('Comprehensive Viva Voce', 'CSE4227', '2.00', 'Dr. K. M. Rezanur Rahman');

-- --------------------------------------------------------

--
-- Table structure for table `first_info`
--

CREATE TABLE `first_info` (
  `Subject_name` varchar(255) NOT NULL,
  `Subject_code` varchar(20) NOT NULL,
  `Credit` decimal(11,2) NOT NULL,
  `Teacher` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

--
-- Dumping data for table `first_info`
--

INSERT INTO `first_info` (`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES
('Communicative English', 'ENG1131', '3.00', 'Ms. Progaty Liberty'),
('Wave, Optics & Thermodynamics', 'PHY1132', '3.00', 'Sujan Kumar Das'),
('Introduction to Business', 'BUS1123', '2.00', 'Rezaul Karim'),
('Differential & Integral Calculas', 'MAT1134', '3.00', 'Anowar Hossain'),
('Electricity,Magnetism and Electrical Circuit', 'EEE1135', '3.00', 'Dr. K. M. Rezanur Rahman'),
('Electricity,Magnetism and Electrical Circuit Lab', 'EEE11P6', '0.75', 'Dr. K. M. Rezanur Rahman'),
('Computer Fundamentals', 'CSE1127', '2.00', 'Saria Islam'),
('Computer Fundamentals Lab', 'CSE11P8', '0.75', 'A.S.M Mahmudul Hasan');

-- --------------------------------------------------------

--
-- Table structure for table `fourth_details`
--

CREATE TABLE `fourth_details` (
  `Subject Name` varchar(255) NOT NULL,
  `Subject Code` varchar(23) NOT NULL,
  `Credit` decimal(11,2) NOT NULL,
  `Teachers Name` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `fourth_details`
--

INSERT INTO `fourth_details` (`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES
('Introduction to Economics', 'ECO2221', '2.00', 'Shoma Bhatacharjee'),
('Microprocessors and Microcontrollers', 'CSE2232', '3.00', 'Md. Moshiur Rahman'),
('Microprocessors and Assembly Language Lab', 'CSE22P3', '0.75', 'Md. Moshiur Rahman'),
('Information System Analysis and Design', 'CSE2234', '3.00', 'Shah Md. Tanvir Siddiquee'),
('Information System Analysis and Design lab', 'CSE22P5', '0.75', 'Shah Md. Tanvir Siddiquee'),
('Computer Algorithms', 'CSE2236', '3.00', 'A. S. M. Mahmudul Hasan'),
('Computer Algorithms Lab', 'CSE22P7', '1.50', 'A. S. M. Mahmudul Hasan'),
('Database Management System', 'CSE2238', '3.00', 'Saria Islam'),
('Database Management System Lab', 'CSE22P9', '1.50', 'Shaon Bhatta Shuvo');

-- --------------------------------------------------------

--
-- Table structure for table `register_table`
--

CREATE TABLE `register_table` (
  `type` varchar(7) NOT NULL,
  `uni_id` varchar(15) NOT NULL,
  `fullname` varchar(255) NOT NULL,
  `username` varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `email` varchar(50) NOT NULL,
  `Phone_no` varchar(14) NOT NULL,
  `UserType` varchar(5) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

--
-- Dumping data for table `register_table`
--

INSERT INTO `register_table` (`type`, `uni_id`, `fullname`, `username`, `password`, `email`, `Phone_no`, `UserType`) VALUES
('Teacher', '', 'A.S.M. Mahmudul Hasan', 'hasan', '0123456', 'hasan@gmail.com', '+8801856236952', 'U'),
('Student', '16-0-52-801-006', 'Asiqur Rahman', 'asiqur', '123456', 'asiq@gmail.com', '+8801678901263', 'A'),
('Student', '16-0-52-801-016', 'Shuvo Debnath', 'shuvo', '12345', 'shuvodebnath84@gmail.com', '+8801858371506', 'A'),
('Student', '16-0-52-801-017', 'Sarmin Sultana', 'sarmin', '123456', 'sarmin1207@gmail.com', '+8801678901234', 'A'),
('Student', '16-0-52-801-019', 'Al Noman', 'noman', '1234', 'noman@gmail.com', '01856593256', 'U'),
('Student', '16-0-52-801-021', 'Rafiquel Islam Akash', 'akash', '12345', 'akash@gmail.com', '+8801812352019', 'U'),
('Student', '16-0-52-801-027', 'Jonair Hossain', 'jonair', '12345678', 'jonair@gmail.com', '+8801963254125', 'A');

-- --------------------------------------------------------

--
-- Table structure for table `second_info`
--

CREATE TABLE `second_info` (
  `Subject_name` varchar(255) NOT NULL,
  `Subject_code` varchar(20) NOT NULL,
  `Credit` decimal(11,1) NOT NULL,
  `Teacher` varchar(200) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

--
-- Dumping data for table `second_info`
--

INSERT INTO `second_info` (`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES
('Linear Algebra and Differential Equation', 'MAT1231', '3.0', 'Md. Ershaid Ali'),
('Bangladesh Studies', 'HUM1222', '2.0', 'Shilpi Rani Dey'),
('Electronic Device and Circuits', 'EEE1233', '3.0', 'A. B. M. Hasan Talukder'),
('Electronic Device and Circuits Lab', 'EEE12P4', '1.5', 'Dr. K. M. Rezanur Rahman'),
('Digital Logic Design', 'CSE1235', '3.0', 'Dr. Jugal Krishna Das'),
('Digital Logic Design Lab', 'CSE12P6', '1.5', 'A. S. M. Mahmudul Hasan'),
('Structured Programming Language', 'CSE1237', '3.0', 'Md. Mamunur Rashid'),
('Structured Programming Language Lab', 'CSE12P8', '1.5', 'Md. Mamunur Rashid');

-- --------------------------------------------------------

--
-- Table structure for table `seventh_details`
--

CREATE TABLE `seventh_details` (
  `Subject Name` varchar(255) NOT NULL,
  `Subject Code` varchar(12) NOT NULL,
  `Credit` decimal(11,2) NOT NULL,
  `Teachers Name` varchar(60) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `seventh_details`
--

INSERT INTO `seventh_details` (`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES
('Professional Ethics and Cyber Law', 'CSE4121', '2.00', 'Dr. K. M. Rezanur Rahman'),
('Principles of Distributed Systems', 'CSE4132', '3.00', 'Md. Raihan Uddin Ahmed'),
('Artificial Intelligence', 'CSE4133', '3.00', 'Shah Md. Tanvir Siddidquee'),
('Artificial Intelligence Lab', 'CSE41P4', '0.75', 'Shah Md. Tanvir Siddidquee'),
('Web Engineering', 'CSE4135', '3.00', 'A.S.M Mahmudul Hasan'),
('Web Engineering Lab', 'CSE41P6', '1.50', 'A.S.M Mahmudul Hasan'),
('Computer Graphics and Multimedia System', 'CSE4137', '3.00', 'Md. Moshiur Rahman'),
('Computer Graphics and Multimedia System Lab', 'CSE41P8', '0.75', 'Md. Moshiur Rahman');

-- --------------------------------------------------------

--
-- Table structure for table `sixth_details`
--

CREATE TABLE `sixth_details` (
  `Subject Name` varchar(255) NOT NULL,
  `Subject Code` varchar(23) NOT NULL,
  `Credit` decimal(11,2) NOT NULL,
  `Teachers Name` varchar(70) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `sixth_details`
--

INSERT INTO `sixth_details` (`Subject Name`, `Subject Code`, `Credit`, `Teachers Name`) VALUES
('E-Commerce', 'CSE3221', '2.00', 'Dr. K. M. Rezanur Rahman'),
('Human Computer Interaction', 'CSE3232', '3.00', 'Shah Md. Tanvir Siddidquee'),
('Computer Networks', 'CSE3233', '3.00', 'A.S.M Mahmudul Hasan'),
('Computer Networks Lab', 'CSE32P4', '1.50', 'A.S.M Mahmudul Hasan'),
('Computer Peripherals and Interfacing', 'CSE3235', '3.00', 'Md. Moshiur Rahman'),
('Computer Peripherals and Interfacing Lab', 'CSE32P6', '0.75', 'Md. Moshiur Rahman'),
('Software Engineering', 'CSE3237', '3.00', 'Md. Moshiur Rahman'),
('Software Development Project', 'CSE32P8', '1.50', 'Md. Moshiur Rahman'),
('Technical Writing and Seminar', 'CSE32P9', '1.50', 'Dr. K. M. Rezanur Rahman');

-- --------------------------------------------------------

--
-- Table structure for table `s_info`
--

CREATE TABLE `s_info` (
  `Subject_name` varchar(100) NOT NULL,
  `Subject_code` varchar(44) NOT NULL,
  `Credit` decimal(11,1) NOT NULL,
  `Teacher` varchar(44) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `s_info`
--

INSERT INTO `s_info` (`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES
('Advanced Database Management System', 'CSE3136', '3.0', 'Md. Raihan Uddin Ahmed'),
('Advanced Database Management System Lab', 'CSE31P7', '1.5', 'Md. Raihan Uddin Ahmed'),
('Data & Telecommunication', 'CSE3133', '3.0', 'Rubaiya Rahman'),
('Numerical Analysis Lab', 'CSE31P9', '1.5', 'Dr. K.M. Rezanur Rahman'),
('Object Oriented Programming-II Lab', 'CSE31P8', '1.5', 'A.S.M Mahmudul Hasan'),
('Operating System', 'CSE3134', '3.0', 'Dr. Jugal Krishna Das'),
('Operating System Lab', 'CSE31P5', '1.5', 'Md. Moshiur Rahman'),
('Statistics & Probability', 'MAT3131', '3.0', 'Dr. Abu Sayeed Md. Ripon Rauf'),
('Theory of Computation', 'CSE3122', '2.0', 'Shah Md. Tanvir Siddiquee');

-- --------------------------------------------------------

--
-- Table structure for table `third_info`
--

CREATE TABLE `third_info` (
  `Subject_name` varchar(255) NOT NULL,
  `Subject_code` varchar(20) NOT NULL,
  `Credit` decimal(11,1) NOT NULL,
  `Teacher` varchar(60) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

--
-- Dumping data for table `third_info`
--

INSERT INTO `third_info` (`Subject_name`, `Subject_code`, `Credit`, `Teacher`) VALUES
('Coordinate Geometry and Vector Analysis', 'MAT2131', '3.0', 'Md. Ershaid Ali'),
('Chemistry', 'CHE2122', '2.0', 'Dr. Joyanta Kumar Das'),
('Discrete Mathematics', 'CSE2133', '3.0', 'Dr. Jugal Krishna Das'),
('Computer Architecture and Organization', 'CSE2134', '3.0', 'Md. Moshiur Rahman'),
('Data Structure', 'CSE2135', '3.0', 'Saria Islam'),
('Data Structure Lab', 'CSE21P6', '1.5', 'Saria Islam'),
('Object Oriented Programming', 'CSE2137', '3.0', 'Md. Raihan Uddin Ahmed'),
('Object Oriented Programming-I Lab', 'CSE21P8', '1.5', 'A.S.M Mahmudul Hasan');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `register_table`
--
ALTER TABLE `register_table`
  ADD UNIQUE KEY `uni_id` (`uni_id`,`username`),
  ADD UNIQUE KEY `email` (`email`,`Phone_no`);

--
-- Indexes for table `s_info`
--
ALTER TABLE `s_info`
  ADD PRIMARY KEY (`Subject_name`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
