# Firestore Collection Schema

## users/{uid}
Primary player profile and economy state.

| Field | Type | Description |
|-------|------|-------------|
| displayName | string | Player display name |
| mmr | int | Ranked matchmaking rating |
| coins | int | Soft currency |
| gems | int | Premium currency |
| seasonXp | int | Current season pass XP |
| clanId | string? | Active clan reference |

## career/{uid}
Career mode progression (mirrors local save).

## matches/{matchId}
Completed match records with optional replay URL in Cloud Storage.

## leaderboards/global
Sorted by `mmr` descending. Use Cloud Functions to recalculate ranks nightly.

## clans/{clanId}
Club system with subcollection `members/{uid}`.

## tournaments/{id}
User-created and official tournament brackets.

## Security Rules (starter)
```
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /users/{userId} {
      allow read: if request.auth != null;
      allow write: if request.auth.uid == userId;
    }
    match /career/{userId} {
      allow read, write: if request.auth.uid == userId;
    }
    match /leaderboards/global/{userId} {
      allow read: if true;
      allow write: if false; // server-side only
    }
  }
}
```
