# 🔰 CICD Injection 專案說明

本專案用於 CI/CD 過程中建構與部署多種應用程式（.NET、Java、Node.js），並透過 Kubernetes 進行部署與管理。

## 🗂️ cicd-injection 專案結構
```
.
├── .github
├── k8s
│   ├── deployment.yaml
│   ├── gateway.yaml
│   ├── hpa.yaml
│   ├── ingress.yaml
│   ├── namespace.yaml
│   ├── pv.yaml
│   ├── pvc.yaml
│   ├── route.yaml
│   ├── job.yaml
│   ├── crobjob.yaml
│   └── service.yaml
└── dockerfiles
    ├── dotnet
    │   └── Dockerfile
    ├── java
    │   └── Dockerfile
    └── npm
        └── Dockerfile
```

`cicd-injection` 中共有三個分支，`main` 提供相關參考文件，`DEV-RELEASE`、`SIT-RELEASE` 分別對應不同的部署環境

## 📁 `.github/`
目錄內含 Repository 使用的 CICD Workflow 公版，請勿刪除或加入至 `.gitignore` 中

## 📁 `k8s/`

此目錄包含 Kubernetes 所需的部署資源：

| 檔案名稱         | 說明                                      |
|------------------|-------------------------------------------|
| `deployment.yaml` | 定義應用的 Deployment 配置                |
| `gateway.yaml`    | 定義 Gateway API 的路由與流量入口設定     |
| `hpa.yaml`        | 定義 Horizontal Pod Autoscaler，自動擴縮  |
| `ingress.yaml`    | 定義 Ingress 設定（如未使用 Gateway）      |
| `namespace.yaml`  | 定義所使用的命名空間                      |
| `pv.yaml`         | 定義 PersistentVolume（持久性儲存）       |
| `pvc.yaml`        | 定義 PersistentVolumeClaim（存儲需求鏈）    |
| `route.yaml`      | 定義 HTTP Route 或其他路由設定        |
| `job.yaml`        | 定義一次性任務        |
| `cronjob.yaml`    | 定義定期性任務        |
| `service.yaml`    | 定義應用對外暴露的 Service 資源           |

## 📁 `dockerfiles/`

此目錄包含三種主要開發語言的建構環境設定：

##### 📂 `dotnet/`

| 檔案名稱         | 說明                                 |
|------------------|--------------------------------------|
| `Dockerfile`      | 建立 .NET 應用容器映像的 Docker 設定 |

NuGet 使用的 NuGet.Config 於 CI/CD Pipeline 中會自動建立

##### 📂 `java/`

| 檔案名稱         | 說明                                  |
|------------------|---------------------------------------|
| `Dockerfile`      | 建立 Java 應用容器映像的 Docker 設定 |

Maven 使用的 settings.xml 於 CI/CD Pipeline 中會自動建立

##### 📂 `npm/`

| 檔案名稱         | 說明                                   |
|------------------|----------------------------------------|
| `Dockerfile`      | 建立 Node.js 應用容器映像的 Docker 設定 |

NPM 使用的 .npmrc 於 CI/CD Pipeline 中會自動建立

## 📦 合併 cicd-injection 建構自動化內容
每種程式語言的皆有提供對應的 Dockerfile 與 Private Library Repository 可供編譯與建構容器映像檔，建構完成後可使用 `k8s/` 目錄下的資源 YAML 進行部署。

### 🛠️ 合併 cicd-injection 至開發目錄
進入本機開發的 git repository 目錄下，並切換至 `main` 分支執行

```
cd <path/to/repository-source/> # <-- 改為本機的專案開發目錄
git checkout main
```

新增 `cicd-injection` 遠端連結，並下載分支資訊

```
git remote add cicd-injection https://hi0lgitetser01.intra.nhi.gov.tw/CICD/cicd-injection
git fetch cicd-injection
```

合併 `cicd-injection` 遠端 `main` 分支至本地端 `main` 分支，另外保留本地端 `README.md` 與替換 `.gitignore` 文件

```
git merge cicd-injection/main --allow-unrelated-histories
git checkout --ours README.md
git checkout --theirs .gitignore
git add README.md .gitignore
git commit -m "Merge cicd-injection/main into main"
```

建立部署用分支 `DEV-RELEASE` 與 `SIT-RELEASE`

```
git branch DEV-RELEASE
git branch SIT-RELEASE
```

切換回 `main` 分支，將合併專案檔案包含分支同步至專案 Repository

```
git push --all -u origin
```

移除 `cicd-injection` 遠端資料

```
git remote remove cicd-injection
```

### ⚙️ 設定 Dockerfile 與 Kubernetes Resources

#### 📄 設定 `Dockerfile`
進入本機開發的 git repository 目錄下執行，複製 dotnet | java | npm 使用的 Dockerfile 至 Repository 根目錄下

```
cd <path/to/repository-source/>
cp dockerfiles/<dotnet|java|npm>/* .
```

開啟 `Dockerfile`，修改編譯檔案相對路徑，並依照程式需求修改對外服務的 Port 與啟動的 Entry Point 方式

```
# 例： .Net
RUN ........... <./path/to/*.csproj>  # <-- 修改 csproj 的相對路徑

EXPOSE 8080  # <-- 修改 Port
ENTRYPOINT ["dotnet", "AppName.dll"]  # <-- 修改 dll 名稱
```

📌 若在 Image 針對 APP 有其他特殊設定(如新增、修改檔案、建立目錄、)，請自行在 Dockerfile 中增加 ([官方 Dockerfile 語法規格](https://docs.docker.com/reference/dockerfile/))



#### 📄 設定 `Kubernetes Resources`
- Kubernetes 主要需修改的部份與相關的說明已註譯於各 YAML 檔案中，請依照應用需求修改 ([Kubernetes 資源定義](https://kubernetes.io/docs/concepts/))
- 如無需要用到的資源(如 PV、PVC)請 **自行刪除**，以免部署時造成錯誤


## 🕹️ 進入自動化流程
- 進入 Github 中專案的 Repository
- 選擇 `Pull requests` 分頁，點選 `New pull request` 建立新的合併請求，合併進 `DEV-RELEASE` 為部署至 `開發區(DEV)` 環境，合併進 `SIT-RELEASE` 為部署至 `測試區(SIT)` 環境
- 填寫本次合併的相關記錄訊息後，點選 `Create pull request` 提出申請
- PO 或 PM 人員進入 `Pull requests` 分頁 中可在列表中看到新的申請，點選 `Merge pull request` > `Confirm merge` 即可進行合併
- 當 `Pull requests` 分頁中的狀態顯示為 `Merged` 表示已合併完成，在上方 `Actions` 分頁裡即可開到目前 CI/CD workflow 狀態與內容


#### 更新 cicd-injection

```
cd <path/to/repository-source/>

# 更新 remote 資料
git fetch cicd-injection

# 合併 main 分支的更新
git checkout main
git merge cicd-injection/main -m "Update from cicd-injection/main"
git rm -f README.md
git commit --amend --no-edit

# 推送更新到 repository 的遠端
git push origin main
```
