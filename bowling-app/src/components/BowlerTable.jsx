function BowlerTable({ bowlers, loading, error }) {
  if (loading) return <p className="table-message">Loading bowlers…</p>;
  if (error) return <p className="table-message table-error">Error: {error}</p>;
  if (!bowlers?.length) return <p className="table-message">No bowlers found.</p>;

  return (
    <div className="table-wrapper">
      <table className="bowler-table">
        <thead>
          <tr>
            <th>Bowler Name</th>
            <th>Team Name</th>
            <th>Address</th>
            <th>City</th>
            <th>State</th>
            <th>Zip</th>
            <th>Phone Number</th>
          </tr>
        </thead>
        <tbody>
          {bowlers.map((b) => (
            <tr key={`${b.bowlerName}-${b.teamName}-${b.phoneNumber}`}>
              <td>{b.bowlerName}</td>
              <td>{b.teamName}</td>
              <td>{b.address}</td>
              <td>{b.city}</td>
              <td>{b.state}</td>
              <td>{b.zip}</td>
              <td>{b.phoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default BowlerTable;
