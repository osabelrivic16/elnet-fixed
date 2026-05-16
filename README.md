# Contributing Guidelines for Gym Membership Systema

## ⬇️ Project Plan ⬇️  
[View the project plan](https://www.canva.com/design/DAGg2UWPN48/DIB7xU4N_Nkq4AS1EnwlDQ/edit?utm_content=DAGg2UWPN48&utm_campaign=designshare&utm_medium=link2&utm_source=sharebutton)

## ⬇️ Design ⬇️ 
[View the project design](https://www.figma.com/design/XYOlvNGpEKplJjfV97RG2Q/Gym-Client-Based-Website-and-Gym-Management-System-UI-Design-(Community)?node-id=0-1&t=9iUfyEnRvGlD8pnG-1)


## Follow the steps below to contribute effectively.

## 🔹 Forking the Repository
1. Click the **Fork** button on the repository page.

## 🔹 Contributing via Cloning

### 1️⃣ Clone the Repository
Run the following command to clone the forked repository to your local machine:
```sh
git clone <your-forked-repo-url>
```

### 2️⃣ Make Changes and Commit
1. Check the status of your changes:
   ```sh
   git status
   ```
2. If files appear in **red**, stage them:
   ```sh
   git add .
   ```
3. If files appear in **green**, commit them with a message:
   ```sh
   git commit -m "Your commit message"
   ```
4. Push the changes to your forked repository:
   ```sh
   git push
   ```

### 3️⃣ Create a Pull Request
1. Go to your forked repository on GitHub.
2. Click **"This branch is # commits ahead"**.
3. Click the **"Create Pull Request"** button.
4. Fill in the details and submit the pull request.

---

## 🔹 Contributing via Adding a File

### 1️⃣ Upload a File via GitHub
1. Go to your forked repository on GitHub.
2. Click **"Add file" → "Upload files"**.
3. Drag and drop or select your file(s).
4. Add a commit message.
5. Click **"Commit changes"**.

### 2️⃣ Create a Pull Request
Follow the same steps as mentioned in the **Create a Pull Request** section above.

---

## 🔹 Keeping Your Fork Updated

### 1️⃣ Sync Your Fork
1. Go to your forked repository on GitHub.
2. Click the **"Sync Fork"** button.
3. Click **"Update Branch"** (if available).

### 2️⃣ Update Your Local Clone
Run the following command to check your remote repositories:
```sh
git remote -v
```
To fetch and merge the latest changes:
```sh
git fetch
git merge 
```
---

## 🛠️ Setting Up the Local Database (MySQL Import Instructions)

If you're setting up the project locally, follow these steps to import the MySQL database:

### 🧾 Required Files
Make sure you have the following `.sql` dump files (included in the repo or shared separately):

- `gymdb_memberdb.sql`
- `gymdb_logs.sql`
- `gymdb_login.sql`

### 🧑‍💻 Using MySQL Workbench

1. **Open MySQL Workbench** and connect to your local MySQL server  
   *(Default host: `127.0.0.1`, Port: `3306`, User: `root`, Password: `root`)*

2. **Create the database schema**:
   - Go to the **Schemas** panel
   - Right-click ➜ **Create Schema**
   - Name it: `gymdb`
   - Click **Apply** ➜ **Apply** ➜ **Finish**

3. **Set `gymdb` as the default schema**:
   - Right-click `gymdb` ➜ **Set as Default Schema**

4. **Import the SQL files** (repeat for each):
   - Click **File > Open SQL Script**
   - Select a file (e.g., `gymdb_memberdb.sql`)
   - If not already included, add the line:
     ```sql
     USE gymdb;
     ```
   - Click the ⚡️ **Execute** button or press `Ctrl+Shift+Enter`

5. **Verify import**:
   - Run this SQL query:
     ```sql
     SHOW TABLES;
     ```
   - You should see:
     ```
     +----------------+
     | Tables_in_gymdb|
     +----------------+
     | memberdb       |
     | logs           |
     | login          |
     +----------------+
     ```

> ✅ Your local database is now ready and will be used by the project when running locally.




