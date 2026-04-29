import { render, screen } from "@testing-library/react";
import App from "./App";

describe("App", () => {
  it("renders GenUI title", () => {
    render(<App />);
    expect(screen.getByText("GenUI")).toBeInTheDocument();
  });
});
