CREATE DATABASE  IF NOT EXISTS `plane_and_train_tickets` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `plane_and_train_tickets`;
-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: plane_and_train_tickets
-- ------------------------------------------------------
-- Server version	8.0.45

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `carriage_seats`
--

DROP TABLE IF EXISTS `carriage_seats`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `carriage_seats` (
  `seat_id` int NOT NULL AUTO_INCREMENT,
  `carriage_number` int NOT NULL,
  `carriage_class` varchar(30) NOT NULL,
  `seat_num` int NOT NULL,
  `price_multiplier` decimal(3,2) DEFAULT '1.00',
  PRIMARY KEY (`seat_id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `carriage_seats`
--

LOCK TABLES `carriage_seats` WRITE;
/*!40000 ALTER TABLE `carriage_seats` DISABLE KEYS */;
INSERT INTO `carriage_seats` VALUES (1,1,'1-й клас',14,1.50),(2,4,'2-й клас',28,1.00),(3,6,'Купе',12,1.20),(4,9,'Плацкарт',35,0.70),(5,2,'Люкс (СВ)',4,2.00);
/*!40000 ALTER TABLE `carriage_seats` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `passengers`
--

DROP TABLE IF EXISTS `passengers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `passengers` (
  `passenger_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) NOT NULL,
  `document_number` varchar(30) NOT NULL,
  `email` varchar(100) NOT NULL,
  `phone` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`passenger_id`),
  UNIQUE KEY `email` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `passengers`
--

LOCK TABLES `passengers` WRITE;
/*!40000 ALTER TABLE `passengers` DISABLE KEYS */;
INSERT INTO `passengers` VALUES (1,'Коваленко Олена','КМ123456','kovalenko.o@example.com','+380501112233'),(2,'Бондаренко Андрій','СН654321','bondarenko.a@example.com','+380672223344'),(3,'Ткаченко Марія','АА987654','tkachenko.m@example.com','+380933334455'),(4,'Шевченко Дмитро','ВВ456789','shevchenko.d@example.com','+380504445566'),(5,'Мельник Софія','ЕС321654','melnyk.s@example.com','+380675556677');
/*!40000 ALTER TABLE `passengers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `sold_train_tickets`
--

DROP TABLE IF EXISTS `sold_train_tickets`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `sold_train_tickets` (
  `ticket_id` int NOT NULL AUTO_INCREMENT,
  `trip_id` int DEFAULT NULL,
  `seat_id` int DEFAULT NULL,
  `passenger_id` int DEFAULT NULL,
  `purchase_datetime` timestamp NOT NULL,
  `final_price` decimal(10,2) NOT NULL,
  `payment_method` varchar(30) DEFAULT 'Card',
  `status` varchar(20) DEFAULT 'Paid',
  PRIMARY KEY (`ticket_id`)
) ENGINE=InnoDB AUTO_INCREMENT=141 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `sold_train_tickets`
--

LOCK TABLES `sold_train_tickets` WRITE;
/*!40000 ALTER TABLE `sold_train_tickets` DISABLE KEYS */;
INSERT INTO `sold_train_tickets` VALUES (1,1,1,1,'2026-12-07 06:15:00',750.00,'ApplePay','Paid'),(2,1,2,1,'2026-12-07 06:15:00',500.00,'ApplePay','Paid'),(3,2,3,2,'2026-12-07 07:42:00',720.00,'Card','Paid'),(4,3,2,3,'2026-12-07 08:20:00',450.00,'GooglePay','Paid'),(5,4,4,4,'2026-12-07 09:05:00',490.00,'Card','Paid'),(6,5,5,5,'2026-12-07 10:30:00',1600.00,'Card','Paid'),(7,2,4,1,'2026-12-07 12:18:00',420.00,'Cash','Paid'),(8,3,1,2,'2026-12-07 13:50:00',675.00,'ApplePay','Paid'),(9,4,3,3,'2026-12-07 15:10:00',840.00,'GooglePay','Paid'),(10,5,2,4,'2026-12-07 16:45:00',800.00,'Card','Paid'),(11,2,5,5,'2026-12-06 07:05:00',1200.00,'Card','Paid'),(12,2,3,5,'2026-12-06 07:05:00',720.00,'Card','Paid'),(13,1,2,1,'2026-12-06 08:12:00',500.00,'ApplePay','Paid'),(14,3,4,2,'2026-12-06 09:40:00',315.00,'Cash','Paid'),(15,5,1,3,'2026-12-06 10:55:00',1200.00,'GooglePay','Paid'),(16,4,3,4,'2026-12-06 12:10:00',840.00,'Card','Paid'),(17,1,1,5,'2026-12-06 13:22:00',750.00,'ApplePay','Paid'),(18,2,4,1,'2026-12-06 14:48:00',420.00,'Card','Paid'),(19,5,2,2,'2026-12-06 16:15:00',800.00,'GooglePay','Paid'),(20,3,1,3,'2026-12-06 18:30:00',675.00,'Card','Paid'),(21,4,5,4,'2026-12-05 06:50:00',1400.00,'Card','Paid'),(22,4,3,4,'2026-12-05 06:50:00',840.00,'Card','Paid'),(23,1,2,5,'2026-12-05 08:33:00',500.00,'ApplePay','Paid'),(24,2,3,1,'2026-12-05 09:19:00',720.00,'Card','Paid'),(25,5,2,2,'2026-12-05 11:04:00',800.00,'Cash','Paid'),(26,3,2,3,'2026-12-05 12:45:00',450.00,'GooglePay','Paid'),(27,1,1,4,'2026-12-05 14:00:00',750.00,'Card','Paid'),(28,2,5,5,'2026-12-05 15:25:00',1200.00,'ApplePay','Paid'),(29,4,4,1,'2026-12-05 17:10:00',490.00,'Card','Paid'),(30,5,1,2,'2026-12-05 19:05:00',1200.00,'GooglePay','Paid'),(31,1,1,3,'2026-12-04 07:40:00',750.00,'GooglePay','Paid'),(32,2,3,4,'2026-12-04 08:15:00',720.00,'Card','Paid'),(33,3,2,5,'2026-12-04 09:50:00',450.00,'ApplePay','Paid'),(34,4,4,1,'2026-12-04 10:30:00',490.00,'Cash','Paid'),(35,5,5,2,'2026-12-04 12:00:00',1600.00,'Card','Paid'),(36,1,2,3,'2026-12-04 13:12:00',500.00,'GooglePay','Paid'),(37,2,4,4,'2026-12-04 14:40:00',420.00,'Card','Paid'),(38,4,3,5,'2026-12-04 15:55:00',840.00,'ApplePay','Paid'),(39,5,2,1,'2026-12-04 17:20:00',800.00,'Card','Paid'),(40,3,1,2,'2026-12-04 18:45:00',675.00,'Card','Paid'),(41,2,5,1,'2026-12-03 08:05:00',1200.00,'ApplePay','Paid'),(42,2,3,1,'2026-12-03 08:05:00',720.00,'ApplePay','Paid'),(43,1,2,2,'2026-12-03 09:30:00',500.00,'Card','Paid'),(44,3,2,3,'2026-12-03 10:45:00',450.00,'GooglePay','Paid'),(45,4,4,4,'2026-12-03 11:50:00',490.00,'Cash','Paid'),(46,5,1,5,'2026-12-03 13:10:00',1200.00,'Card','Paid'),(47,1,1,1,'2026-12-03 14:25:00',750.00,'ApplePay','Paid'),(48,2,4,2,'2026-12-03 15:40:00',420.00,'Card','Paid'),(49,4,3,3,'2026-12-03 16:55:00',840.00,'GooglePay','Paid'),(50,5,2,4,'2026-12-03 18:15:00',800.00,'Card','Paid'),(51,3,1,5,'2026-12-02 07:20:00',675.00,'Card','Paid'),(52,4,5,1,'2026-12-02 08:45:00',1400.00,'ApplePay','Paid'),(53,5,2,2,'2026-12-02 09:55:00',800.00,'Card','Paid'),(54,1,2,3,'2026-12-02 11:15:00',500.00,'GooglePay','Paid'),(55,2,3,4,'2026-12-02 12:30:00',720.00,'Cash','Paid'),(56,4,4,5,'2026-12-02 13:45:00',490.00,'Card','Paid'),(57,1,1,1,'2026-12-02 14:50:00',750.00,'ApplePay','Paid'),(58,2,5,2,'2026-12-02 16:05:00',1200.00,'Card','Paid'),(59,5,1,3,'2026-12-02 17:30:00',1200.00,'GooglePay','Paid'),(60,3,2,4,'2026-12-02 19:00:00',450.00,'Card','Paid'),(61,5,2,5,'2026-12-01 07:10:00',800.00,'GooglePay','Paid'),(62,1,1,1,'2026-12-01 08:25:00',750.00,'ApplePay','Paid'),(63,2,3,2,'2026-12-01 09:40:00',720.00,'Card','Paid'),(64,3,2,3,'2026-12-01 10:50:00',450.00,'Cash','Paid'),(65,4,3,4,'2026-12-01 12:15:00',840.00,'Card','Paid'),(66,5,5,5,'2026-12-01 13:35:00',1600.00,'GooglePay','Paid'),(67,1,2,1,'2026-12-01 14:55:00',500.00,'ApplePay','Paid'),(68,2,4,2,'2026-12-01 16:10:00',420.00,'Card','Paid'),(69,4,4,3,'2026-12-01 17:25:00',490.00,'GooglePay','Paid'),(70,1,1,4,'2026-12-01 18:50:00',750.00,'Card','Paid'),(71,1,1,2,'2026-12-08 06:40:00',750.00,'Card','Paid'),(72,1,2,2,'2026-12-08 06:40:00',500.00,'Card','Paid'),(73,2,3,3,'2026-12-08 08:15:00',720.00,'ApplePay','Paid'),(74,3,2,4,'2026-12-08 09:30:00',450.00,'GooglePay','Paid'),(75,4,5,5,'2026-12-08 11:05:00',1400.00,'Card','Paid'),(76,5,4,1,'2026-12-08 12:20:00',560.00,'Cash','Paid'),(77,2,1,3,'2026-12-08 13:50:00',900.00,'ApplePay','Paid'),(78,4,3,4,'2026-12-08 15:15:00',840.00,'Card','Paid'),(79,1,4,5,'2026-12-08 16:45:00',350.00,'GooglePay','Paid'),(80,5,2,1,'2026-12-08 18:10:00',800.00,'Card','Paid'),(81,2,3,1,'2026-12-09 06:30:00',720.00,'GooglePay','Paid'),(82,3,2,2,'2026-12-09 07:55:00',450.00,'Card','Paid'),(83,4,3,3,'2026-12-09 09:20:00',840.00,'ApplePay','Paid'),(84,5,1,4,'2026-12-09 10:45:00',1200.00,'Card','Paid'),(85,1,2,5,'2026-12-09 12:10:00',500.00,'Cash','Paid'),(86,2,4,2,'2026-12-09 13:35:00',420.00,'Card','Paid'),(87,4,4,3,'2026-12-09 15:00:00',490.00,'ApplePay','Paid'),(88,5,2,4,'2026-12-09 16:25:00',800.00,'GooglePay','Paid'),(89,1,1,5,'2026-12-09 17:50:00',750.00,'Card','Paid'),(90,3,1,1,'2026-12-09 19:05:00',675.00,'Card','Paid'),(91,4,5,3,'2026-12-10 07:15:00',1400.00,'ApplePay','Paid'),(92,4,3,3,'2026-12-10 07:15:00',840.00,'ApplePay','Paid'),(93,5,2,4,'2026-12-10 08:50:00',800.00,'Card','Paid'),(94,1,2,5,'2026-12-10 10:15:00',500.00,'GooglePay','Paid'),(95,2,1,1,'2026-12-10 11:40:00',900.00,'Card','Paid'),(96,3,2,2,'2026-12-10 13:05:00',450.00,'Cash','Paid'),(97,4,3,4,'2026-12-10 14:30:00',840.00,'Card','Paid'),(98,5,4,5,'2026-12-10 15:55:00',560.00,'ApplePay','Paid'),(99,1,4,1,'2026-12-10 17:20:00',350.00,'Card','Paid'),(100,2,3,2,'2026-12-10 18:45:00',720.00,'GooglePay','Paid'),(101,5,1,5,'2026-12-11 06:50:00',1200.00,'Card','Paid'),(102,1,2,1,'2026-12-11 08:10:00',500.00,'GooglePay','Paid'),(103,2,3,2,'2026-12-11 09:35:00',720.00,'ApplePay','Paid'),(104,3,2,3,'2026-12-11 11:00:00',450.00,'Card','Paid'),(105,4,4,4,'2026-12-11 12:25:00',490.00,'Cash','Paid'),(106,5,2,5,'2026-12-11 13:50:00',800.00,'Card','Paid'),(107,1,1,2,'2026-12-11 15:15:00',750.00,'ApplePay','Paid'),(108,2,4,3,'2026-12-11 16:40:00',420.00,'Card','Paid'),(109,4,5,4,'2026-12-11 18:00:00',1400.00,'GooglePay','Paid'),(110,3,1,1,'2026-12-11 19:15:00',675.00,'Card','Paid'),(111,2,5,4,'2026-12-12 07:05:00',1200.00,'Card','Paid'),(112,2,3,4,'2026-12-12 07:05:00',720.00,'Card','Paid'),(113,3,2,5,'2026-12-12 08:40:00',450.00,'ApplePay','Paid'),(114,4,3,1,'2026-12-12 10:05:00',840.00,'GooglePay','Paid'),(115,5,2,2,'2026-12-12 11:30:00',800.00,'Card','Paid'),(116,1,2,3,'2026-12-12 12:55:00',500.00,'Cash','Paid'),(117,2,3,5,'2026-12-12 14:20:00',720.00,'ApplePay','Paid'),(118,4,4,1,'2026-12-12 15:45:00',490.00,'Card','Paid'),(119,5,1,2,'2026-12-12 17:10:00',1200.00,'GooglePay','Paid'),(120,1,4,3,'2026-12-12 18:35:00',350.00,'Card','Paid'),(121,3,2,1,'2026-12-13 07:20:00',450.00,'GooglePay','Paid'),(122,4,5,2,'2026-12-13 08:45:00',1400.00,'Card','Paid'),(123,5,4,3,'2026-12-13 10:10:00',560.00,'ApplePay','Paid'),(124,1,1,4,'2026-12-13 11:35:00',750.00,'Card','Paid'),(125,2,4,5,'2026-12-13 13:00:00',420.00,'Cash','Paid'),(126,3,1,2,'2026-12-13 14:25:00',675.00,'Card','Paid'),(127,4,4,3,'2026-12-13 15:50:00',490.00,'ApplePay','Paid'),(128,5,2,4,'2026-12-13 17:15:00',800.00,'GooglePay','Paid'),(129,1,2,5,'2026-12-13 18:30:00',500.00,'Card','Paid'),(130,2,3,1,'2026-12-13 19:40:00',720.00,'Card','Paid'),(131,4,3,5,'2026-12-14 06:45:00',840.00,'ApplePay','Paid'),(132,5,1,1,'2026-12-14 08:10:00',1200.00,'Card','Paid'),(133,1,2,2,'2026-12-14 09:35:00',500.00,'GooglePay','Paid'),(134,2,5,3,'2026-12-14 11:00:00',1200.00,'Card','Paid'),(135,3,2,4,'2026-12-14 12:25:00',450.00,'Cash','Paid'),(136,4,3,5,'2026-12-14 13:50:00',840.00,'Card','Paid'),(137,5,2,1,'2026-12-14 15:15:00',800.00,'ApplePay','Paid'),(138,1,4,2,'2026-12-14 16:40:00',350.00,'GooglePay','Paid'),(139,2,3,3,'2026-12-14 18:05:00',720.00,'Card','Paid'),(140,4,5,4,'2026-12-14 19:20:00',1400.00,'Card','Paid');
/*!40000 ALTER TABLE `sold_train_tickets` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `trains`
--

DROP TABLE IF EXISTS `trains`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `trains` (
  `train_id` int NOT NULL AUTO_INCREMENT,
  `train_number` varchar(20) NOT NULL,
  `route_name` varchar(150) NOT NULL,
  `train_type` varchar(50) NOT NULL,
  `departure_station` varchar(100) NOT NULL,
  `arrival_station` varchar(100) NOT NULL,
  PRIMARY KEY (`train_id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `trains`
--

LOCK TABLES `trains` WRITE;
/*!40000 ALTER TABLE `trains` DISABLE KEYS */;
INSERT INTO `trains` VALUES (1,'743К','Київ — Львів','Інтерсіті+','Київ-Пасажирський','Львів'),(2,'091Л','Львів — Київ','Нічний швидкий','Львів','Київ-Пасажирський'),(3,'732К','Київ — Дніпро','Інтерсіті+','Київ-Пасажирський','Дніпро-Головний'),(4,'012Ш','Львів — Одеса','Нічний експрес','Львів','Одеса-Головна'),(5,'715К','Київ — Перемишль','Інтерсіті+','Київ-Пасажирський','Перемишль Головний');
/*!40000 ALTER TABLE `trains` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `trips`
--

DROP TABLE IF EXISTS `trips`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `trips` (
  `trip_id` int NOT NULL AUTO_INCREMENT,
  `train_id` int DEFAULT NULL,
  `departure_datetime` timestamp NOT NULL,
  `arrival_datetime` timestamp NOT NULL,
  `base_price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`trip_id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `trips`
--

LOCK TABLES `trips` WRITE;
/*!40000 ALTER TABLE `trips` DISABLE KEYS */;
INSERT INTO `trips` VALUES (1,1,'2026-12-09 15:30:00','2026-12-09 20:45:00',500.00),(2,2,'2026-12-10 20:15:00','2026-12-11 04:30:00',600.00),(3,3,'2026-12-11 04:50:00','2026-12-11 10:35:00',450.00),(4,4,'2026-12-12 18:40:00','2026-12-13 06:15:00',700.00),(5,5,'2026-12-14 09:05:00','2026-12-14 18:20:00',800.00);
/*!40000 ALTER TABLE `trips` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-07 20:16:54
