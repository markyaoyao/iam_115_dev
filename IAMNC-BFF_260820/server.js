import express from "express";
import cors from "cors";
import dotenv from "dotenv";
import iamRoutes from "./src/routes/iam.js";

// 日誌收集器
class LogCollector {
  constructor(maxLogs = 1000) {
    this.logs = [];
    this.maxLogs = maxLogs;
    this.originalConsole = {
      log: console.log,
      error: console.error,
      warn: console.warn,
      info: console.info,
    };
    this.setupLogCapture();
  }

  setupLogCapture() {
    const self = this;

    console.log = function (...args) {
      self.addLog("log", args);
      self.originalConsole.log.apply(console, args);
    };

    console.error = function (...args) {
      self.addLog("error", args);
      self.originalConsole.error.apply(console, args);
    };

    console.warn = function (...args) {
      self.addLog("warn", args);
      self.originalConsole.warn.apply(console, args);
    };

    console.info = function (...args) {
      self.addLog("info", args);
      self.originalConsole.info.apply(console, args);
    };
  }

  addLog(level, args) {
    const logEntry = {
      timestamp: new Date().toISOString(),
      level: level,
      message: args
        .map((arg) =>
          typeof arg === "object" ? JSON.stringify(arg, null, 2) : String(arg)
        )
        .join(" "),
      args: args,
    };

    this.logs.push(logEntry);

    // 保持日誌數量在限制內
    if (this.logs.length > this.maxLogs) {
      this.logs.shift();
    }
  }

  getLogs(level = null, limit = null, since = null) {
    let filteredLogs = this.logs;

    // 按級別過濾
    if (level) {
      filteredLogs = filteredLogs.filter((log) => log.level === level);
    }

    // 按時間過濾
    if (since) {
      const sinceDate = new Date(since);
      filteredLogs = filteredLogs.filter(
        (log) => new Date(log.timestamp) >= sinceDate
      );
    }

    // 限制數量
    if (limit) {
      filteredLogs = filteredLogs.slice(-limit);
    }

    return filteredLogs;
  }

  clearLogs() {
    this.logs = [];
  }

  getStats() {
    const stats = {
      total: this.logs.length,
      byLevel: {},
    };

    this.logs.forEach((log) => {
      stats.byLevel[log.level] = (stats.byLevel[log.level] || 0) + 1;
    });

    return stats;
  }
}

// 初始化日誌收集器
const logCollector = new LogCollector();

dotenv.config();

const app = express();
const PORT = process.env.PORT || 7267;

// 環境檢測函數（提前定義）
// 環境檢測函數（簡化版：只區分本機與其他）
const detectEnvironment = () => {
  const apiIamUrl = process.env.API_IAM_URL || "";
  const port = PORT;

  // 判斷是否為本機環境
  if (port == 7267 || apiIamUrl.includes("localhost")) {
    return "localhost";
  } else {
    return "remote";
  }
};

// 根據環境動態設定 API_BASE_URL
// 注意：不要在這裡加 /iamncapi，因為 controller 中的路徑已經包含了
const currentEnv = detectEnvironment();
export const API_BASE_URL =
  process.env.API_BASE_URL ||
  (currentEnv === "localhost"
    ? "http://localhost:7266"
    : "http://h20-iamnc-api-svc.med3h20.svc.cluster.local:8001");

export const API_IAM_URL =
  process.env.API_IAM_URL || "https://med3appdev.intra.nhi.gov.tw/iamncbff";

// 獲取環境配置信息
// 獲取環境配置信息（簡化版）
const getEnvironmentConfig = () => {
  const currentEnv = detectEnvironment();

  // 簡化的環境配置
  const envConfigs = {
    localhost: {
      name: "Local Development",
      description: "本機開發環境",
      expected_api_base_url: "http://localhost:7266",
      expected_api_iam_url: `http://localhost:${PORT}/iamncbff`,
      default_port: 7267,
    },
    remote: {
      name: "Remote Environment",
      description: "遠端環境 (dev/sit/uat/prod)",
      expected_api_base_url:
        "http://h20-iamnc-api-svc.med3h20.svc.cluster.local:8001",
      expected_api_iam_url: "https://*.intra.nhi.gov.tw/iamncbff",
      default_port: 8003,
    },
  };

  const config = envConfigs[currentEnv];

  return {
    current: currentEnv,
    config: config,
    all_environments: Object.keys(envConfigs),
    // 實際使用的配置
    actual: {
      api_base_url: API_BASE_URL,
      api_iam_url: API_IAM_URL,
      port: PORT,
    },
    // 配置驗證
    validation: {
      api_base_url_match: API_BASE_URL === config.expected_api_base_url,
      api_iam_url_match: API_IAM_URL === config.expected_api_iam_url,
      port_match: PORT == config.default_port,
    },
  };
};

// 統一錯誤處理中間件
const errorHandler = (err, req, res, next) => {
  console.error("[ERROR]", err);

  // 記錄錯誤詳情
  const errorInfo = {
    message: err.message,
    stack: err.stack,
    url: req.url,
    method: req.method,
    timestamp: new Date().toISOString(),
  };

  // 根據錯誤類型返回適當的狀態碼
  let statusCode = 500;
  if (err.name === "ValidationError") statusCode = 400;
  if (err.name === "UnauthorizedError") statusCode = 401;
  if (err.name === "ForbiddenError") statusCode = 403;
  if (err.name === "NotFoundError") statusCode = 404;

  res.status(statusCode).json({
    success: false,
    error: {
      message: err.message,
      type: err.name || "ServerError",
      timestamp: errorInfo.timestamp,
    },
    ...(process.env.NODE_ENV === "development" && { stack: err.stack }),
  });
};

// 設置CORS選項
const corsOptions = {
  origin: true,
  methods: ["GET", "POST", "PUT", "DELETE"],
  allowedHeaders: [
    "Content-Type",
    "Authorization",
    "x-user-id",
    "x-branch-code",
  ],
  credentials: true,
};

app.use((req, res, next) => {
  console.log("[REQ]", req.method, req.url);

  console.log("[HEADERS] All headers:", JSON.stringify(req.headers, null, 2));

  const importantHeaders = [
    "x-user-id",
    "x-branch-code",
    "authorization",
    "content-type",
  ];
  importantHeaders.forEach((headerName) => {
    const value = req.headers[headerName];
    if (value) {
      console.log(`[HEADER] ${headerName}: ${value}`);
    } else {
      console.log(`[HEADER] ${headerName}: NOT FOUND`);
    }
  });

  next();
});

app.use(cors(corsOptions));
app.use(express.json());
app.use(express.urlencoded({ extended: true }));

// URL清理中間件 - 移除隱藏的Unicode字符
app.use((req, res, next) => {
  // 清理URL中的零寬度空格和其他隱藏字符
  const originalUrl = req.url;
  req.url = req.url
    .replace(/[\u200B-\u200D\uFEFF]/g, "") // 移除零寬度空格、零寬度非斷開空格、字節順序標記等
    .replace(/%E2%80%8B/g, "") // 移除URL編碼的零寬度空格
    .replace(/%E2%80%8C/g, "") // 移除URL編碼的零寬度非斷開符
    .replace(/%E2%80%8D/g, "") // 移除URL編碼的零寬度結合符
    .replace(/%EF%BB%BF/g, ""); // 移除URL編碼的BOM

  if (originalUrl !== req.url) {
    console.log(`[URL CLEANED] ${originalUrl} -> ${req.url}`);
  }

  next();
});

// 設定路由
app.use("/iamncbff", iamRoutes); // 統一路由前綴

// 健康檢查端點
app.get("/iamncbff/health", (req, res) => {
  const envInfo = getEnvironmentConfig();
  const isLocalhost = PORT == 7267 || API_IAM_URL.includes("localhost");

  res.status(200).json({
    status: "OK",
    timestamp: new Date().toISOString(),
    service: "IAMNC BFF Server",
    version: "1.0.0",

    // 當前環境信息
    environment: {
      current: envInfo.current,
      name: envInfo.config.name,
      description: envInfo.config.description,
      all_environments: envInfo.all_environments,
    },

    // 網路配置
    network: {
      current_port: PORT,
      expected_port: envInfo.config.default_port,
      api_base_url: envInfo.actual.api_base_url,
      api_iam_url: envInfo.actual.api_iam_url,
      expected_api_base_url: envInfo.config.expected_api_base_url,
      expected_api_iam_url: envInfo.config.expected_api_iam_url,
      localhost_url: isLocalhost ? `http://localhost:${PORT}/iamncbff` : null,
    },

    // 端點列表
    endpoints: {
      health: isLocalhost
        ? `http://localhost:${PORT}/iamncbff/health`
        : `${API_IAM_URL}/health`,
      logs: isLocalhost
        ? `http://localhost:${PORT}/iamncbff/logs`
        : `${API_IAM_URL}/logs`,
      api_base: isLocalhost
        ? `http://localhost:${PORT}/iamncbff/`
        : `${API_IAM_URL}/`,
      logs_live: isLocalhost
        ? `http://localhost:${PORT}/iamncbff/show/live`
        : `${API_IAM_URL}/show/live`,
    },

    // 系統信息
    system: {
      node_env: process.env.NODE_ENV || "localhost",
      working_directory: process.cwd(),
      platform: process.platform,
      node_version: process.version,
      uptime_seconds: Math.floor(process.uptime()),
    },

    // 配置檢查
    config_validation: {
      port_match: envInfo.validation.port_match,
      api_base_url_match: envInfo.validation.api_base_url_match,
      api_iam_url_match: envInfo.validation.api_iam_url_match,
      api_url_configured: !!API_BASE_URL,
      iam_url_configured: !!API_IAM_URL,
      environment_detected: envInfo.current !== "unknown",
    },
  });
});

// 日誌查看端點
app.get("/iamncbff/logs", (req, res) => {
  try {
    const { level, limit, since, format = "json" } = req.query;
    console.log(
      `查看日誌請求 - level: ${level}, limit: ${limit}, since: ${since}, format: ${format}`
    );
    const logs = logCollector.getLogs(
      level,
      limit ? parseInt(limit) : null,
      since
    );
    const stats = logCollector.getStats();

    if (format === "text") {
      // 純文字格式
      const textOutput = logs
        .map(
          (log) =>
            `[${log.timestamp}] ${log.level.toUpperCase()}: ${log.message}`
        )
        .join("\n");

      res.set("Content-Type", "text/plain; charset=utf-8");
      res.send(textOutput);
    } else {
      // JSON 格式
      res.status(200).json({
        status: "SUCCESS",
        timestamp: new Date().toISOString(),
        stats: stats,
        filters: {
          level: level || "all",
          limit: limit ? parseInt(limit) : "all",
          since: since || "all time",
        },
        logCount: logs.length,
        logs: logs,
        usage: {
          examples: [
            "/iamncbff/logs?level=error",
            "/iamncbff/logs?limit=50",
            "/iamncbff/logs?since=2025-10-16T00:00:00.000Z",
            "/iamncbff/logs?format=text",
            "/iamncbff/logs?level=log&limit=10&format=text",
          ],
        },
      });
    }
  } catch (error) {
    console.error("取得日誌失敗:", error);
    res.status(500).json({
      status: "ERROR",
      timestamp: new Date().toISOString(),
      error: "取得日誌失敗",
      originalError: error.message,
    });
  }
});

// 即時日誌監控端點（Server-Sent Events）
app.get("/iamncbff/show/live", (req, res) => {
  try {
    const { level } = req.query;

    console.log(`啟動即時日誌監控 - level: ${level || "all"}`);

    // 設定 SSE headers
    res.writeHead(200, {
      "Content-Type": "text/event-stream; charset=utf-8",
      "Cache-Control": "no-cache",
      Connection: "keep-alive",
      "Access-Control-Allow-Origin": "*",
      "Access-Control-Allow-Headers": "Cache-Control",
    });

    // 輔助函數：確保 UTF-8 編碼正確
    const sendSSEMessage = (data) => {
      const jsonString = JSON.stringify(data);
      const utf8Buffer = Buffer.from(jsonString, "utf8");
      res.write(`data: ${utf8Buffer.toString("utf8")}\n\n`);
    };

    // 發送初始訊息
    sendSSEMessage({
      type: "connected",
      timestamp: new Date().toISOString(),
      message: "即時日誌監控已連接",
      filter: level || "all",
    });

    // 存儲原始的 addLog 方法
    const originalAddLog = logCollector.addLog.bind(logCollector);

    // 覆寫 addLog 方法來發送即時更新
    logCollector.addLog = function (logLevel, args) {
      // 先執行原始方法
      originalAddLog(logLevel, args);

      // 如果有級別過濾且不匹配，則不發送
      if (level && logLevel !== level) {
        return;
      }

      // 發送日誌更新
      const logEntry = {
        type: "log",
        timestamp: new Date().toISOString(),
        level: logLevel,
        message: args
          .map((arg) =>
            typeof arg === "object" ? JSON.stringify(arg, null, 2) : String(arg)
          )
          .join(" "),
      };

      sendSSEMessage(logEntry);
    };

    // 當連接關閉時恢復原始方法
    req.on("close", () => {
      logCollector.addLog = originalAddLog;
      console.log("即時日誌監控連接已關閉");
    });
  } catch (error) {
    console.error("啟動即時日誌監控失敗:", error);
    res.status(500).json({
      status: "ERROR",
      timestamp: new Date().toISOString(),
      error: "啟動即時日誌監控失敗",
      originalError: error.message,
    });
  }
});

app.get("/ping", (req, res) => res.json({ pong: true, port: PORT }));

// 統一錯誤處理中間件 (放在最後)
app.use(errorHandler);

// 嘗試啟動服務器，如果端口被占用則自動處理
function startServer(port, retries = 3) {
  const server = app.listen(port, () => {
    const isLocalhost = currentEnv === "localhost";
    const baseUrl = isLocalhost ? `http://localhost:${port}` : API_IAM_URL;
    const podName = process.env.HOSTNAME || "unknown-pod";

    console.log("========================================");
    console.log("🚀 IAMNC BFF 服務已啟動");
    console.log("========================================");
    console.log(
      `環境: ${currentEnv === "localhost" ? "本地開發" : "K8s 部署"}`
    );
    console.log(`監聽端口: ${port}`);
    if (!isLocalhost) {
      console.log(`Pod 名稱: ${podName}`);
      console.log(
        `服務內部位址: http://iamnc-bff-svc.med3h20.svc.cluster.local:8003`
      );
    }
    console.log(`後端 API: ${API_BASE_URL}`);
    console.log("----------------------------------------");
    console.log("📍 服務端點:");
    console.log(`  BFF 服務: ${baseUrl}/iamncbff`);
    console.log(`  健康檢查: ${baseUrl}/iamncbff/health`);
    console.log(`  日誌查看: ${baseUrl}/iamncbff/logs`);
    console.log(`  即時監控: ${baseUrl}/iamncbff/show/live`);
    if (isLocalhost) {
      console.log(`  Ping: http://localhost:${port}/ping`);
    }
    console.log("========================================");
  });

  server.on("error", (error) => {
    if (error.code === "EADDRINUSE" && retries > 0) {
      console.log(
        `端口 ${port} 被占用，等待 2 秒後重試... (剩餘重試次數: ${retries})`
      );
      setTimeout(() => {
        server.close();
        startServer(port, retries - 1);
      }, 2000);
    } else if (error.code === "EADDRINUSE") {
      console.error(`端口 ${port} 已被占用，重試次數已用完，請手動清理端口`);
      process.exit(1);
    } else {
      console.error("服務器啟動錯誤:", error);
      process.exit(1);
    }
  });

  process.on("SIGTERM", () => {
    console.log("收到 SIGTERM 信號，正在關閉服務器...");
    server.close(() => {
      console.log("服務器已關閉");
      process.exit(0);
    });
  });

  process.on("SIGINT", () => {
    console.log("收到 SIGINT 信號，正在關閉服務器...");
    server.close(() => {
      console.log("服務器已關閉");
      process.exit(0);
    });
  });

  return server;
}

// 啟動服務器
startServer(PORT);

export const env = process.env;
