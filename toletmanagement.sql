-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Sep 09, 2025 at 01:44 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `toletmanagement`
--

-- --------------------------------------------------------

--
-- Table structure for table `aboutus`
--

CREATE TABLE `aboutus` (
  `Id` int(11) NOT NULL,
  `Title` varchar(200) NOT NULL,
  `Description` text NOT NULL,
  `ImageUrl` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `bookings`
--

CREATE TABLE `bookings` (
  `Id` int(11) NOT NULL,
  `UserId` int(11) NOT NULL,
  `PropertyId` int(11) NOT NULL,
  `SeatId` int(11) DEFAULT NULL,
  `BookingDate` datetime NOT NULL,
  `Status` varchar(50) NOT NULL,
  `AmountPaid` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bookings`
--

INSERT INTO `bookings` (`Id`, `UserId`, `PropertyId`, `SeatId`, `BookingDate`, `Status`, `AmountPaid`) VALUES
(1, 4, 1, 1, '2025-09-08 20:23:18', 'Confirmed', 2300.00),
(2, 4, 1, NULL, '2025-09-08 21:37:56', 'Confirmed', 45000.00),
(3, 4, 3, NULL, '2025-09-08 21:40:18', 'Pending', 32000.00),
(4, 4, 5, NULL, '2025-09-08 21:43:57', 'Confirmed', 38000.00),
(5, 4, 8, NULL, '2025-09-08 23:18:19', 'Booked', 28000.00);

-- --------------------------------------------------------

--
-- Table structure for table `properties`
--

CREATE TABLE `properties` (
  `Id` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Location` varchar(200) NOT NULL,
  `Description` text NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `ImageUrl` varchar(2048) NOT NULL,
  `OwnerId` int(11) NOT NULL,
  `Category` varchar(255) NOT NULL,
  `Latitude` double DEFAULT NULL,
  `Longitude` double DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `properties`
--

INSERT INTO `properties` (`Id`, `Name`, `Location`, `Description`, `Price`, `ImageUrl`, `OwnerId`, `Category`, `Latitude`, `Longitude`) VALUES
(1, 'Gulshan Lakeview Apartments', 'Gulshan, Dhaka', 'A modern and luxurious 3-bedroom apartment overlooking the Gulshan lake. Perfect for families seeking a premium lifestyle.', 45000.00, 'https://placehold.co/600x400/007bff/white?text=Gulshan+Apartment', 1, 'Family', 23.7925, 90.4078),
(2, 'Banani Executive Suites', 'Banani, Dhaka', 'Stylish and fully-furnished bachelor suite in the heart of Banani. Close to cafes, restaurants, and offices.', 25000.00, 'https://placehold.co/600x400/6610f2/white?text=Banani+Suites', 2, 'Bachelor', 23.794, 90.4043),
(3, 'Dhanmondi Green Corner', 'Dhanmondi, Dhaka', 'A cozy and quiet 2-bedroom family flat near Dhanmondi Lake, surrounded by greenery and essential amenities.', 32000.00, 'https://placehold.co/600x400/28a745/white?text=Dhanmondi+Home', 1, 'Family', 23.7465, 90.376),
(4, 'Bashundhara Student Hub', 'Bashundhara R/A, Dhaka', 'Affordable and secure student accommodation with multiple available seats. Close to major universities.', 8000.00, 'https://placehold.co/600x400/dc3545/white?text=Student+Hub', 2, 'Hostel', 23.8153, 90.4255),
(5, 'Uttara Skyview Residence', 'Uttara, Dhaka', 'Spacious 4-bedroom apartment on a high floor with a great view. Ideal for large families.', 38000.00, 'https://placehold.co/600x400/17a2b8/white?text=Uttara+Residence', 1, 'Family', 23.8769, 90.3881),
(6, 'Mirpur Central Living', 'Mirpur, Dhaka', 'An affordable 1-room sublet in a prime location in Mirpur, with easy access to public transport.', 12000.00, 'https://placehold.co/600x400/ffc107/black?text=Mirpur+Living', 2, 'Sublet', 23.8103, 90.3663),
(7, 'Mohammadpur Bachelor Point', 'Mohammadpur, Dhaka', 'Well-maintained flat with several available seats for bachelors. Includes all modern amenities.', 9500.00, 'https://placehold.co/600x400/fd7e14/white?text=Bachelor+Point', 1, 'Bachelor', 23.7629, 90.3587),
(8, 'Baily Road Classic Flat', 'Baily Road, Dhaka', 'A classic and elegant family apartment in the cultural hub of Baily Road. Close to schools and theaters.', 28000.00, 'https://placehold.co/600x400/20c997/white?text=Baily+Road+Flat', 2, 'Family', 23.7435, 90.4067),
(9, 'Old Dhaka Heritage Home', 'Old Dhaka', 'A room available for sublet in a traditional home in the heart of Old Dhaka. Experience the authentic culture.', 7000.00, 'https://placehold.co/600x400/6f42c1/white?text=Heritage+Home', 1, 'Sublet', 23.7104, 90.4074),
(10, 'Motijheel Men\'s Hostel', 'Motijheel, Dhaka', 'Secure and clean hostel seats available for students and job holders in the commercial district of Motijheel.', 6500.00, 'https://placehold.co/600x400/343a40/white?text=Men\'s+Hostel', 2, 'Hostel', 23.7295, 90.4169),
(11, 'Boshundhora Housing', 'uttara', 'sdsd', 3400.00, 'https://www.google.com/imgres?q=uttara&imgurl=https%3A%2F%2Fwww.uttara.ac.bd%2Fwp-content%2Fuploads%2F2025%2F06%2FUttara_University_Campus.webp%3Fx54590&imgrefurl=https%3A%2F%2Fwww.uttara.ac.bd%2F&docid=1q3WbMSePuz7sM&tbnid=rl0w-LD4DsIhnM&vet=12ahUKEwi6mojU08OPAxXHbmwGHa5fBs8QM3oECBIQAA..i&w=717&h=573&hcb=2&ved=2ahUKEwi6mojU08OPAxXHbmwGHa5fBs8QM3oECBIQAA', 5, 'Bachelor', 23.909058, 90.70804),
(12, 'uttara hosing ', 'lonfons', 'sds', 2000.00, 'https://www.google.com/imgres?q=uttara&imgurl=https%3A%2F%2Fwww.uttara.ac.bd%2Fwp-content%2Fuploads%2F2025%2F06%2FUttara_University_Campus.webp%3Fx54590&imgrefurl=https%3A%2F%2Fwww.uttara.ac.bd%2F&docid=1q3WbMSePuz7sM&tbnid=rl0w-LD4DsIhnM&vet=12ahUKEwi6mojU08OPAxXHbmwGHa5fBs8QM3oECBIQAA..i&w=717&h=573&hcb=2&ved=2ahUKEwi6mojU08OPAxXHbmwGHa5fBs8QM3oECBIQAA', 5, 'Bachelor', 23.813602, 90.374495),
(13, 'lols apartment', 'badda', 'isdjs9djs', 23000.00, 'https://www.google.com/imgres?q=uttara&imgurl=https%3A%2F%2Fwww.uttara.ac.bd%2Fwp-content%2Fuploads%2F2025%2F06%2FUttara_University_Campus.webp%3Fx54590&imgrefurl=https%3A%2F%2Fwww.uttara.ac.bd%2F&docid=1q3WbMSePuz7sM&tbnid=rl0w-LD4DsIhnM&vet=12ahUKEwi6mojU08OPAxXHbmwGHa5fBs8QM3oECBIQAA..i&w=717&h=573&hcb=2&ved=2ahUKEwi6mojU08OPAxXHbmwGHa5fBs8QM3oECBIQAA', 5, 'Family', 23.827341, 90.393331);

-- --------------------------------------------------------

--
-- Table structure for table `seats`
--

CREATE TABLE `seats` (
  `Id` int(11) NOT NULL,
  `SeatNumber` varchar(255) NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Description` text DEFAULT NULL,
  `IsAvailable` bit(1) NOT NULL DEFAULT b'1',
  `PropertyId` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `seats`
--

INSERT INTO `seats` (`Id`, `SeatNumber`, `Price`, `Description`, `IsAvailable`, `PropertyId`) VALUES
(1, '101A-1', 2300.00, 'asdhasd djashd', b'0', 1),
(2, '101-A', 4400.00, 'sadasd', b'1', 10),
(3, '101A-1', 3000.00, 'sdsjdsid', b'1', 11);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `name` varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `email` varchar(255) NOT NULL,
  `role` enum('Admin','Owner','User') NOT NULL,
  `number` varchar(20) NOT NULL,
  `address` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id`, `name`, `password`, `email`, `role`, `number`, `address`) VALUES
(1, 'obaidul', 'obaidul12', 'admin1@gmail.com', 'Admin', '01234567890', '123 Admin Avenue, Dhaka'),
(2, 'mariha', 'mariha12', 'admin2@gmail.com', 'Admin', '01234567890', '123 Admin Avenue, Dhaka'),
(3, 'nitu', 'nitu12', 'admin3@gmail.com', 'Admin', '01234567890', '123 Admin Avenue, Dhaka'),
(4, 'Obaidul Haque', 'obaidul12', 'saki.obidul@gmail.com', 'User', '01883440377', 'flat-1/D,bhovon-2,shopno Danga,Shahajahan market road,Hazaribagh model town ,hazaribagh,dhaka.'),
(5, 'BariyalaObaidul', 'saki1212', 'bariyala@gmail.com', 'Owner', '01889288928', 'duerhwweouroah');

-- --------------------------------------------------------

--
-- Table structure for table `wishlistitems`
--

CREATE TABLE `wishlistitems` (
  `Id` int(11) NOT NULL,
  `UserId` int(11) NOT NULL,
  `PropertyId` int(11) NOT NULL,
  `SeatId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `wishlistitems`
--

INSERT INTO `wishlistitems` (`Id`, `UserId`, `PropertyId`, `SeatId`) VALUES
(3, 4, 8, NULL);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `aboutus`
--
ALTER TABLE `aboutus`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `bookings`
--
ALTER TABLE `bookings`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `fk_bookings_user` (`UserId`),
  ADD KEY `fk_bookings_property` (`PropertyId`),
  ADD KEY `fk_bookings_seat` (`SeatId`);

--
-- Indexes for table `properties`
--
ALTER TABLE `properties`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `fk_properties_owner` (`OwnerId`);

--
-- Indexes for table `seats`
--
ALTER TABLE `seats`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `fk_seats_property` (`PropertyId`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `wishlistitems`
--
ALTER TABLE `wishlistitems`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_WishlistItems_UserId` (`UserId`),
  ADD KEY `IX_WishlistItems_PropertyId` (`PropertyId`),
  ADD KEY `IX_WishlistItems_SeatId` (`SeatId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `aboutus`
--
ALTER TABLE `aboutus`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `bookings`
--
ALTER TABLE `bookings`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `properties`
--
ALTER TABLE `properties`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `seats`
--
ALTER TABLE `seats`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `wishlistitems`
--
ALTER TABLE `wishlistitems`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `bookings`
--
ALTER TABLE `bookings`
  ADD CONSTRAINT `fk_bookings_property` FOREIGN KEY (`PropertyId`) REFERENCES `properties` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_bookings_seat` FOREIGN KEY (`SeatId`) REFERENCES `seats` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_bookings_user` FOREIGN KEY (`UserId`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `properties`
--
ALTER TABLE `properties`
  ADD CONSTRAINT `fk_properties_owner` FOREIGN KEY (`OwnerId`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `seats`
--
ALTER TABLE `seats`
  ADD CONSTRAINT `fk_seats_property` FOREIGN KEY (`PropertyId`) REFERENCES `properties` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `wishlistitems`
--
ALTER TABLE `wishlistitems`
  ADD CONSTRAINT `FK_WishlistItems_Properties_PropertyId` FOREIGN KEY (`PropertyId`) REFERENCES `properties` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_WishlistItems_Seats_SeatId` FOREIGN KEY (`SeatId`) REFERENCES `seats` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_WishlistItems_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
