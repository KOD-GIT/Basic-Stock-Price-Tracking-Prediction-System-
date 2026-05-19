import pandas as pd
import glob
from pathlib import Path

# Path to the CSV files in this project
csv_dir = Path(__file__).resolve().parent.parent / "CSV_Files" / "CSVFiles"
all_files = [f for f in glob.glob(str(csv_dir / "*.csv")) if "combined_price_data.csv" not in Path(f).name]

print("CSV files found:", all_files)  # Debugging line to check found files

# Initialize an empty list to hold DataFrames
dataframes = []

# Loop through each file
for file in all_files:
    print(f"Reading file: {file}")  # Debugging line
    try:
        # Read the file and skip the header
        df = pd.read_csv(file, header=0)  # Skip the header
        
        # Check if StockID exists and handle non-finite values
        if 'StockID' in df.columns:
            # Drop rows where StockID is NaN or infinite
            df = df[pd.to_numeric(df['StockID'], errors='coerce').notnull()]  # Keep only valid StockID rows
            df['StockID'] = df['StockID'].astype(int)  # Convert to integer
            print(f"Converted StockID to integer for {file}.")  # Debugging line
        
        dataframes.append(df)
        print(f"Successfully read {file}, shape: {df.shape}")  # Debugging line
    except Exception as e:
        print(f"Error reading {file}: {e}")  # Print any errors encountered

# Check if dataframes list is empty
if not dataframes:
    print("No dataframes to concatenate.")  # Debugging line
else:
    # Combine all DataFrames into one
    combined_data = pd.concat(dataframes, ignore_index=True)

    # Save the combined DataFrame to a new CSV file.
    # NOTE: header=False is intentional — SQL Loader reads column names from the
    # .ctl control file, not from the CSV. Adding a header row would cause
    # ORA-01722 (invalid number) when loading the first row into numeric columns.
    output_file = csv_dir / "combined_price_data.csv"
    combined_data.to_csv(output_file, index=False, header=False)
    print(f"Combined data saved to '{output_file}'.")
