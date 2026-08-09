interface ErrorStateProps {
  messages: string[];
}

export function ErrorState({ messages }: ErrorStateProps) {
  if (messages.length === 0) {
    return null;
  }

  return (
    <ul className="state state--error">
      {messages.map((message) => (
        <li key={message}>{message}</li>
      ))}
    </ul>
  );
}
