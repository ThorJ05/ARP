import { serve } from "bun";
import index from "./index.html";

// Serves the React app. All data comes from the API (server/API), so there are no routes here
// except the page itself.
const server = serve({
  routes: {
    // every address gets index.html, and React Router shows the right page
    "/*": index,
  },

  development: process.env.NODE_ENV !== "production" && {
    // reload the browser when a file changes
    hmr: true,

    // show the browser's console messages in the terminal too
    console: true,
  },
});

console.log(`Client running at ${server.url}`);
