/*
SQLyog Community v13.3.1 (64 bit)
MySQL - 8.0.42 : Database - crm_db
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`crm_db` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `crm_db`;

/*Table structure for table `activities` */

DROP TABLE IF EXISTS `activities`;

CREATE TABLE `activities` (
  `id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int NOT NULL,
  `activity_type` varchar(30) COLLATE utf8mb4_turkish_ci NOT NULL,
  `description` text COLLATE utf8mb4_turkish_ci,
  `activity_date` datetime DEFAULT CURRENT_TIMESTAMP,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `customer_id` (`customer_id`),
  CONSTRAINT `activities_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

/*Data for the table `activities` */

insert  into `activities`(`id`,`customer_id`,`activity_type`,`description`,`activity_date`,`is_active`,`created_at`,`updated_at`) values 
(1,1,'Arama','İlk tanışma görüşmesi yapıldı.','2026-07-03 22:39:17',1,'2026-07-03 22:39:17','2026-07-03 22:39:17'),
(2,2,'Toplanti','Sözleşme detayları görüşüldü.','2026-07-03 22:39:17',1,'2026-07-03 22:39:17','2026-07-03 22:39:17'),
(3,1,'Arama','İlk tanışma görüşmesi yapıldı.','2026-07-04 09:26:43',1,'2026-07-04 09:26:43','2026-07-04 09:26:43'),
(4,2,'Toplanti','Sözleşme detayları görüşüldü.','2026-07-04 09:26:43',1,'2026-07-04 09:26:43','2026-07-04 09:26:43');

/*Table structure for table `contacts` */

DROP TABLE IF EXISTS `contacts`;

CREATE TABLE `contacts` (
  `id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int NOT NULL,
  `contact_name` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `note` text COLLATE utf8mb4_turkish_ci,
  `contact_date` datetime DEFAULT CURRENT_TIMESTAMP,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `customer_id` (`customer_id`),
  CONSTRAINT `contacts_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

/*Data for the table `contacts` */

insert  into `contacts`(`id`,`customer_id`,`contact_name`,`note`,`contact_date`,`is_active`,`created_at`,`updated_at`) values 
(1,1,'ABC Yazılım Ltd.','Merhaba iyi günler.','2026-07-04 20:48:02',1,'2026-07-04 20:48:02','2026-07-04 20:48:02'),
(2,1,'Ahmet Yılmaz','Yeni özellik talepleri konuşuldu, teklif bekliyor.','2026-07-04 20:56:41',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(3,2,'Elif Demir','Sözleşme yenileme görüşmesi yapıldı, olumlu.','2026-07-04 20:56:41',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(4,3,'Mehmet Kaya','Teknik ekip ile entegrasyon detayları görüşüldü.','2026-07-04 20:56:41',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(5,4,'Zeynep Arslan','Fiyat teklifi gönderildi, geri dönüş bekleniyor.','2026-07-04 20:56:41',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(6,5,'Can Öztürk','İlk tanışma görüşmesi, ihtiyaç analizi yapıldı.','2026-07-04 20:56:41',1,'2026-07-04 20:56:41','2026-07-04 20:56:41');

/*Table structure for table `crm_tasks` */

DROP TABLE IF EXISTS `crm_tasks`;

CREATE TABLE `crm_tasks` (
  `id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int DEFAULT NULL,
  `title` varchar(150) COLLATE utf8mb4_turkish_ci NOT NULL,
  `due_date` datetime DEFAULT NULL,
  `is_done` tinyint(1) DEFAULT '0',
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `customer_id` (`customer_id`),
  CONSTRAINT `crm_tasks_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

/*Data for the table `crm_tasks` */

insert  into `crm_tasks`(`id`,`customer_id`,`title`,`due_date`,`is_done`,`is_active`,`created_at`,`updated_at`) values 
(1,1,'Teklif dosyası gönder','2026-07-10 10:00:00',0,1,'2026-07-03 22:39:21','2026-07-03 22:39:21'),
(2,2,'Sözleşme imza takibi','2026-07-08 14:00:00',0,1,'2026-07-03 22:39:21','2026-07-03 22:39:21'),
(3,1,'Teklif dosyası gönder','2026-07-10 10:00:00',0,1,'2026-07-04 09:26:50','2026-07-04 09:26:50'),
(4,2,'Sözleşme imza takibi','2026-07-08 14:00:00',0,1,'2026-07-04 09:26:50','2026-07-04 09:26:50');

/*Table structure for table `customers` */

DROP TABLE IF EXISTS `customers`;

CREATE TABLE `customers` (
  `id` int NOT NULL AUTO_INCREMENT,
  `company_name` varchar(150) COLLATE utf8mb4_turkish_ci NOT NULL,
  `tax_number` varchar(30) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `phone` varchar(30) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `email` varchar(100) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `address` varchar(255) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

/*Data for the table `customers` */

insert  into `customers`(`id`,`company_name`,`tax_number`,`phone`,`email`,`address`,`is_active`,`created_at`,`updated_at`) values 
(1,'ABC Yazılım Ltd.','1234567890','05551234567','info@abc.com','İstanbul',0,'2026-07-03 22:39:07','2026-07-04 20:57:12'),
(2,'Deneme Tekstil A.Ş.','9876543210','05559876543','info@deneme.com','Ankara',1,'2026-07-03 22:39:07','2026-07-03 22:39:07'),
(3,'Mavi Elektronik San. Tic.','1122334455','05321112233','info@mavielektronik.com','Bursa',1,'2026-07-04 20:56:40','2026-07-04 20:56:40'),
(4,'Yeşil Gıda Ltd. Şti.','2233445566','05432223344','info@yesilgida.com','İzmir',1,'2026-07-04 20:56:40','2026-07-04 20:56:40'),
(5,'Kartal İnşaat A.Ş.','3344556677','05543334455','info@kartalinsaat.com','Antalya',1,'2026-07-04 20:56:40','2026-07-04 20:56:40'),
(6,'string','string','string','string','string',1,'2026-07-04 22:09:06','2026-07-04 22:09:06'),
(7,'string','string','string','string','string',1,'2026-07-04 22:09:11','2026-07-04 22:09:11'),
(8,'string','string','string','string','string',1,'2026-07-04 22:09:45','2026-07-04 22:09:45'),
(9,'Test Firma API','9998887776','05551110022','test@testfirma.com','Kocaeli',1,'2026-07-04 22:10:18','2026-07-04 22:10:18'),
(10,'Test Firma API','9998887776','05551110022','test@testfirma.com','Kocaeli',1,'2026-07-04 22:10:23','2026-07-04 22:10:23'),
(11,'Atlas Lojistik Ltd. Şti.','','05372184590','iletisim@atlaslojistik.com','İstanbul',1,'2026-07-09 22:28:31','2026-07-09 22:28:31');

/*Table structure for table `opportunities` */

DROP TABLE IF EXISTS `opportunities`;

CREATE TABLE `opportunities` (
  `id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int NOT NULL,
  `title` varchar(150) COLLATE utf8mb4_turkish_ci NOT NULL,
  `amount` decimal(15,2) DEFAULT '0.00',
  `status` varchar(30) COLLATE utf8mb4_turkish_ci DEFAULT 'Beklemede',
  `expected_close_date` date DEFAULT NULL,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `customer_id` (`customer_id`),
  CONSTRAINT `opportunities_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

/*Data for the table `opportunities` */

insert  into `opportunities`(`id`,`customer_id`,`title`,`amount`,`status`,`expected_close_date`,`is_active`,`created_at`,`updated_at`) values 
(1,1,'CRM Lisans Satışı',15000.00,'Beklemede','2026-08-15',1,'2026-07-03 22:39:12','2026-07-03 22:39:12'),
(2,2,'Danışmanlık Hizmeti',8000.00,'Kazanildi','2026-07-20',1,'2026-07-03 22:39:12','2026-07-03 22:39:12'),
(3,1,'Yıllık Bakım Anlaşması',25000.00,'Beklemede','2026-09-01',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(4,3,'ERP Entegrasyon Projesi',45000.00,'Beklemede','2026-08-20',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(5,3,'Donanım Tedariki',12000.00,'Kaybedildi','2026-07-15',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(6,4,'Gıda Takip Sistemi',18000.00,'Kazanildi','2026-06-30',1,'2026-07-04 20:56:41','2026-07-04 20:56:41'),
(7,5,'Saha Yönetim Yazılımı',30000.00,'Beklemede','2026-10-05',1,'2026-07-04 20:56:41','2026-07-04 20:56:41');

/*Table structure for table `users` */

DROP TABLE IF EXISTS `users`;

CREATE TABLE `users` (
  `id` int NOT NULL AUTO_INCREMENT,
  `username` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `password` varchar(255) COLLATE utf8mb4_turkish_ci NOT NULL,
  `full_name` varchar(100) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `role` varchar(20) COLLATE utf8mb4_turkish_ci DEFAULT 'user',
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

/*Data for the table `users` */

insert  into `users`(`id`,`username`,`password`,`full_name`,`role`,`is_active`,`created_at`,`updated_at`) values 
(1,'admin','A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ=','Yönetici Kullanıcı','admin',1,'2026-07-03 22:38:58','2026-07-04 15:59:11'),
(2,'personel1','A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ=','Deneme Personeli','user',1,'2026-07-04 15:48:29','2026-07-04 16:00:04');

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;
