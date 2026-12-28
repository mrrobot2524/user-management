import * as Tooltip from "@radix-ui/react-tooltip";
import { QueryClientProvider } from "@tanstack/react-query";
import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { RouterProvider } from "react-router/dom";
import { queryClient } from "./app/queryClient";
import { router } from "./app/router";
import "./index.css";
import { NotificationBar } from "./shared/notifications/NotificationBar";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <Tooltip.Provider delayDuration={300}>
        <RouterProvider router={router} />
        <NotificationBar />
      </Tooltip.Provider>
    </QueryClientProvider>
  </StrictMode>,
);
