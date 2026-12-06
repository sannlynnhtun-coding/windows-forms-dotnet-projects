create table Users
(
    Id                  int auto_increment
        primary key,
    Username            varchar(50)      not null,
    Password            varchar(255)     not null,
    GoalCalories        double default 0 null,
    GoalPeriod          varchar(20) default 'AllTime' not null,
    TotalCaloriesBurned double default 0 null,
    constraint Username
        unique (Username)
);

create table Activities
(
    Id             int auto_increment
        primary key,
    UserId         int          null,
    ActivityName   varchar(100) not null,
    Metric1        int          not null,
    Metric2        int          not null,
    Metric3        int          not null,
    CaloriesBurned int          null,
    ActivityDate   datetime default current_timestamp null,
    constraint Activities_ibfk_1
        foreign key (UserId) references Users (Id)
);

create index UserId
    on Activities (UserId);



INSERT INTO FitnessTrackingDB.Users (Username, Password, GoalCalories, TotalCaloriesBurned) VALUES ('test', 'test', 2000, 0);
INSERT INTO FitnessTrackingDB.Users (Username, Password, GoalCalories, TotalCaloriesBurned) VALUES ('admin', 'admin', 0, 0);
INSERT INTO FitnessTrackingDB.Users (Username, Password, GoalCalories, TotalCaloriesBurned) VALUES ('sann', 'Test12345678', 0, 0);


INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Swimming', 6, 45, 1, 5);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Running', 10, 12, 2, 2);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Swimming', 6, 12, 4, 2);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Swimming', 6, 12, 23, 4);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Dancing', 8, 12, 45, 6);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Bicycling', 7, 23, 27, 6);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Swimming', 10, 323, 43, 38);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Swimming', 6, 23, 12, 4);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES (1, 'Dancing', 5, 12, 12, 3);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES ( 1, 'Swimming', 10, 453, 43, 51);
INSERT INTO FitnessTrackingDB.Activities (UserId, ActivityName, Metric1, Metric2, Metric3, CaloriesBurned) VALUES ( 1, 'Swimming', 6, 123, 45, 17);
