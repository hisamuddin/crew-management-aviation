-- Run after sizing airports/regions and testing in a staging clone.
-- SQL Server partitioning is range-based, so this maps stable airport bucket IDs.
CREATE PARTITION FUNCTION pf_AirportBucket (int) AS RANGE RIGHT FOR VALUES (100,200,300,400,500);
CREATE PARTITION SCHEME ps_AirportBucket AS PARTITION pf_AirportBucket ALL TO ([PRIMARY]);
-- Add AirportBucket to high-volume operational tables, populate it from the
-- airport dimension, then rebuild clustered indexes on ps_AirportBucket(AirportBucket).
-- For strict regional residency, deploy one database per region and route at gateway level.

